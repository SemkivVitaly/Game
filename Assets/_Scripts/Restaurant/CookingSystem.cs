using UnityEngine;
using System.Collections.Generic;
using System.Linq;
// Assuming usage of Netcode for GameObjects for multiplayer context
using Unity.Netcode;

// --- Helper classes for context (in a real project, these would be in separate files) ---

// Assume Item is a ScriptableObject defining static item data.
// --- Refactored CookingSystem ---

public class CookingSystem : NetworkBehaviour
{
    [Header("Configuration")]
    [Tooltip("Reference to the ItemDatabase for resolving item IDs.")]
    [SerializeField] private ItemDatabase _itemDatabase;

    [Tooltip("All recipes available through this cooking station.")]
    [SerializeField] private List<Recipe> _availableRecipes;

    private Dictionary<int, Recipe> _recipeLookup;

    private void Awake()
    {
        InitializeRecipeLookup();
        ValidateDependencies();
    }

    private void InitializeRecipeLookup()
    {
        _recipeLookup = new Dictionary<int, Recipe>();
        if (_availableRecipes == null) return;

        foreach (var recipe in _availableRecipes)
        {
            if (recipe == null) continue;

            if (_recipeLookup.ContainsKey(recipe.id))
            {
                Debug.LogWarning($"Duplicate recipe ID '{recipe.id}' found for recipe '{recipe.name}'. Overwriting.");
            }
            _recipeLookup[recipe.id] = recipe;
        }
    }

    private void ValidateDependencies()
    {
        if (_itemDatabase == null)
        {
            Debug.LogError("ItemDatabase is not assigned in the CookingSystem inspector!", this);
        }
    }

    /// <summary>
    /// Returns a read-only list of all available recipes.
    /// </summary>
    public IReadOnlyList<Recipe> GetAvailableRecipes() => _availableRecipes.AsReadOnly();

    /// <summary>
    /// Retrieves a recipe by its unique ID. Returns null if not found.
    /// </summary>
    public Recipe GetRecipeByID(int recipeID)
    {
        _recipeLookup.TryGetValue(recipeID, out Recipe recipe);
        return recipe;
    }

    /// <summary>
    /// A client requests to cook an item. This request is sent to the server to be processed.
    /// </summary>
    [ServerRpc(RequireOwnership = false)] // RequireOwnership=false allows non-owners (e.g., a cooking station) to receive this.
    public void CookItemServerRpc(int recipeID, ServerRpcParams rpcParams = default)
    {
        // Get the Player's NetworkObject and Inventory from the client who sent the RPC.
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(rpcParams.Receive.SenderClientId, out var client))
        {
            return; // Client not found.
        }

        PlayerInventory playerInventory = client.PlayerObject.GetComponent<PlayerInventory>();
        if (playerInventory == null)
        {
            Debug.LogError($"Player {client.PlayerObject.name} does not have a PlayerInventory component.");
            return;
        }

        // --- All logic is now securely executed on the server ---

        if (!_recipeLookup.TryGetValue(recipeID, out Recipe recipe))
        {
            Debug.LogWarning($"Client {rpcParams.Receive.SenderClientId} requested to cook an invalid recipe ID: {recipeID}");
            return;
        }

        // 1. Check if player has required ingredients (server-side).
        if (!recipe.CanCraft(playerInventory))
        {
            // Optionally, send a message back to the client indicating failure.
            Debug.Log($"Player {client.PlayerObject.name} failed to cook {recipe.recipeName}: Not enough ingredients.");
            return;
        }

        // 2. Remove ingredients from player inventory (server-side).
        playerInventory.RemoveItems(recipe.ingredients);

        // 3. Create the result item.
        ItemState resultItem = new ItemState
        {
            ItemID = recipe.resultItem.id,
            StackSize = recipe.resultStackSize
            // Other properties like durability could also be defined in the Recipe ScriptableObject.
        };

        // 4. Add the result item to the player's inventory (server-side).
        playerInventory.AddItem(resultItem);

        Debug.Log($"Player {client.PlayerObject.name} successfully cooked {recipe.recipeName}");
    }
}