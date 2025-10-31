using UnityEngine;
using Unity.Netcode;
using System;
using System.Collections.Generic;

/// <summary>
/// Represents a networked cooking station that players can interact with.
/// It handles the logic for starting, processing, and finishing a cooking recipe on the server,
/// while synchronizing the state to all clients for UI and visual feedback.
/// </summary>
[RequireComponent(typeof(NetworkObject))]
public class CookingStation : NetworkBehaviour, IInteractable
{
    [Header("Configuration")]
    [Tooltip("List of recipes this station can cook. Primarily for editor reference or UI population.")]
    [SerializeField] private List<Recipe> availableRecipes = new List<Recipe>();
    [Tooltip("Reference to the database for looking up recipe and item details by ID.")]
    [SerializeField] private ItemDatabase itemDatabase;

    /// <summary>
    /// Invoked when the cooking state changes. Passes true if cooking has started, false if it has stopped.
    /// </summary>
    public event Action<bool> OnCookingStateChanged;
    /// <summary>
    /// Invoked when the cooking timer updates. Passes the current time and the total time.
    /// </summary>
    public event Action<float, float> OnCookingTimerChanged;

    // --- Synchronized State ---
    private readonly NetworkVariable<bool> _isCooking = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<float> _cookingTimer = new(0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    private readonly NetworkVariable<int> _currentRecipeId = new(-1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    // --- Server-Side State ---
    private ulong _cookingPlayerClientId;
    private Recipe _serverCachedRecipe;

    // --- Client-Side State ---
    private Recipe _clientCachedRecipe;

    #region Unity & Netcode Lifecycle

    public override void OnNetworkSpawn()
    {
        // Subscribe to state changes to update client-side visuals and UI.
        _isCooking.OnValueChanged += OnStateChangedClient;
        _currentRecipeId.OnValueChanged += OnStateChangedClient;
        _cookingTimer.OnValueChanged += OnTimerChangedClient;

        // Immediately update state on spawn for late-joining clients.
        OnStateChangedClient(false, _isCooking.Value);
    }

    public override void OnNetworkDespawn()
    {
        // Unsubscribe to prevent memory leaks.
        _isCooking.OnValueChanged -= OnStateChangedClient;
        _currentRecipeId.OnValueChanged -= OnStateChangedClient;
        _cookingTimer.OnValueChanged -= OnTimerChangedClient;
    }

    private void Update()
    {
        // All cooking logic is server-authoritative.
        if (!IsServer) return;

        if (_isCooking.Value)
        {
            _cookingTimer.Value -= Time.deltaTime;
            if (_cookingTimer.Value <= 0)
            {
                FinishCookingServer();
            }
        }
    }

    #endregion

    #region Client-Side Callbacks

    /// <summary>
    /// Called on clients when the cooking state or recipe changes.
    /// This ensures the client has a consistent view of the station's state.
    /// </summary>
    private void OnStateChangedClient(bool previousValue, bool newValue)
    {
        // Cache the recipe on the client to avoid repeated lookups.
        _clientCachedRecipe = GetRecipeById(_currentRecipeId.Value);
        
        OnCookingStateChanged?.Invoke(_isCooking.Value);
        
        // Also fire a timer update to ensure UI is consistent (e.g., shows "5/5" when starting).
        OnTimerChangedClient(0, _cookingTimer.Value);
    }

    /// <summary>
    /// Called on clients when the cooking timer value changes.
    /// </summary>
    private void OnTimerChangedClient(float previousValue, float newValue)
    {
        if (_clientCachedRecipe != null)
        {
            OnCookingTimerChanged?.Invoke(newValue, _clientCachedRecipe.CookingTime);
        }
    }

    #endregion

    #region IInteractable Implementation

    /// <summary>
    /// Gets the interaction prompt text based on the station's current state.
    /// </summary>
    public string GetInteractionPrompt()
    {
        if (_isCooking.Value)
        {
            string recipeName = _clientCachedRecipe != null ? _clientCachedRecipe.RecipeName : "Unknown Item";
            // In a real project, use a localization system to avoid string allocations.
            return $"Cooking: {recipeName} ({Mathf.CeilToInt(_cookingTimer.Value)}s)";
        }
        else
        {
            return "Use Cooking Station";
        }
    }

    /// <summary>
    /// Called when a player interacts with this object.
    /// This should trigger a client-side UI to open, which will then allow the player
    /// to select a recipe and call RequestStartCooking.
    /// </summary>
    public void Interact(PlayerInteraction interactor)
    {
        if (_isCooking.Value)
        {
            // Optionally, show a UI with the current cooking progress.
            Debug.Log("Station is busy.");
            return;
        }

        // On the client, this should open the cooking UI.
        // Example: CookingUIManager.Instance.OpenUI(this, interactor.OwnerInventory);
        Debug.Log("Interaction received. The cooking UI should open now.");
    }

    #endregion

    #region Cooking Logic (Client Request & Server Execution)

    /// <summary>
    /// Called from the client (e.g., from a UI button) to request the server to start cooking.
    /// </summary>
    /// <param name="recipe">The recipe the player wants to cook.</param>
    public void RequestStartCooking(Recipe recipe)
    {
        if (recipe == null) return;

        int recipeId = itemDatabase.GetRecipeId(recipe);
        if (recipeId == -1)
        {
            Debug.LogError($"Recipe '{recipe.RecipeName}' not found in the database. Cannot send request to server.");
            return;
        }

        StartCookingServerRpc(recipeId);
    }

    [ServerRpc(RequireOwnership = false)]
    private void StartCookingServerRpc(int recipeId, ServerRpcParams rpcParams = default)
    {
        if (_isCooking.Value) return; // Station is already busy.

        Recipe recipeToCook = GetRecipeById(recipeId);
        if (recipeToCook == null)
        {
            Debug.LogError($"Server received invalid recipe ID: {recipeId}");
            return;
        }

        ulong senderClientId = rpcParams.Receive.SenderClientId;
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderClientId, out var client))
        {
            Debug.LogError($"Server could not find client with ID: {senderClientId}");
            return;
        }

        var playerInventory = client.PlayerObject.GetComponent<PlayerInventory>();
        if (playerInventory == null)
        {
            Debug.LogError($"Client {senderClientId} does not have a PlayerInventory component.");
            return;
        }

        if (!recipeToCook.CanCraft(playerInventory))
        {
            Debug.Log($"Player {senderClientId} does not have the ingredients for {recipeToCook.RecipeName}.");
            // Optionally, send a ClientRpc to notify the player of failure.
            return;
        }

        // TODO: Implement robust ingredient removal in PlayerInventory.
        // playerInventory.RemoveItems(recipeToCook.Ingredients);
        Debug.Log($"Server: Ingredients for {recipeToCook.RecipeName} would be removed here.");

        // Update server-side cache and synchronized state.
        _serverCachedRecipe = recipeToCook;
        _cookingPlayerClientId = senderClientId;
        _currentRecipeId.Value = recipeId;
        _cookingTimer.Value = recipeToCook.CookingTime;
        _isCooking.Value = true; // Set this last to trigger client updates with all other data ready.
    }

    private void FinishCookingServer()
    {
        if (!IsServer || _serverCachedRecipe == null) return;

        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(_cookingPlayerClientId, out var client))
        {
            var playerInventory = client.PlayerObject.GetComponent<PlayerInventory>();
            if (playerInventory != null)
            {
                // In a real implementation, you would calculate quality, etc.
                ItemState resultItem = new ItemState
                {
                    ItemID = itemDatabase.GetItemID(_serverCachedRecipe.ResultItem),
                    StackSize = 1,
                    // ... other properties
                };

                playerInventory.AddItemServerRpc(resultItem);
                Debug.Log($"Gave {_serverCachedRecipe.RecipeName} to player {_cookingPlayerClientId}.");
            }
        }
        else
        {
            Debug.LogWarning($"Player {_cookingPlayerClientId} disconnected. Cooked item '{_serverCachedRecipe.RecipeName}' was lost.");
            // Optionally, drop the item on the ground here.
        }

        // Reset state
        _isCooking.Value = false;
        _cookingTimer.Value = 0f;
        _currentRecipeId.Value = -1;
        _serverCachedRecipe = null;
        _cookingPlayerClientId = 0;
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Retrieves a recipe from the database by its ID.
    /// For performance, the ItemDatabase should use a Dictionary for O(1) lookups.
    /// </summary>
    private Recipe GetRecipeById(int id)
    {
        if (itemDatabase == null || id < 0) return null;
        return itemDatabase.GetRecipeById(id);
    }

    #endregion
}
