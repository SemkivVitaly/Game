using UnityEngine;
using Unity.Netcode;
using BumStorane.Items;

/// <summary>
/// A networked crafting station that players can interact with.
/// Handles client interaction and server-authoritative crafting logic.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class CraftingStation : NetworkBehaviour, IInteractable
{
    [Header("Crafting Settings")]
    [SerializeField] private string stationName = "Crafting Station";

    // Use NetworkVariable for state that needs to be synced between server and clients.
    private readonly NetworkVariable<bool> isUnlocked = new(true, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [Header("Crafting Components")]
    [SerializeField] private ParticleSystem craftEffect;
    [SerializeField] private AudioClip craftSound;

    [Header("System References")]
    // This reference should ideally be managed by a service locator or singleton pattern.
    [SerializeField] private CraftingSystem craftingSystem;

    private AudioSource audioSource;

    private void Awake()
    {
        // Guaranteed to exist due to [RequireComponent].
        audioSource = GetComponent<AudioSource>();
    }

    public override void OnNetworkSpawn()
    {
        // It's good practice to find dependencies after the network object is spawned.
        // NOTE: Using FindObjectOfType is not ideal. A singleton (e.g., CraftingSystem.Instance)
        // or a service locator pattern would be a more robust and performant solution.
        if (craftingSystem == null)
        {
            craftingSystem = FindObjectOfType<CraftingSystem>();
            if (craftingSystem == null)
            {
                Debug.LogError("CraftingSystem not found in the scene!", this);
            }
        }
    }

    public string GetInteractionPrompt()
    {
        // Read the value from the synchronized NetworkVariable.
        return isUnlocked.Value ? $"Use {stationName}" : $"{stationName} (Locked)";
    }

    public void Interact(PlayerInteraction interactor)
    {
        if (!isUnlocked.Value) return;

        // The interaction logic to open the UI is client-authoritative and is fine.
        // The UI would then be responsible for calling the ServerRpc to craft.
        Debug.Log($"Opening {stationName} UI for player.");
        // Example: UIManager.Instance.OpenCraftingPanel(this, interactor.GetComponent<PlayerInventory>());
    }

    /// <summary>
    /// Server-side RPC to handle a crafting request from a client.
    /// </summary>
    [ServerRpc(RequireOwnership = false)] // Allow any client to call this RPC on this scene object.
    public void CraftItemServerRpc(int recipeIndex, ServerRpcParams rpcParams = default)
    {
        if (craftingSystem == null)
        {
            Debug.LogError("CraftingSystem reference is missing on the server.");
            return;
        }

        // Securely get the sender's client ID from the RPC parameters.
        ulong senderClientId = rpcParams.Receive.SenderClientId;

        // Efficiently get the player's NetworkObject from the NetworkManager.
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(senderClientId, out NetworkClient client) || client.PlayerObject == null)
        {
            Debug.LogError($"Could not find PlayerObject for client ID {senderClientId}");
            return;
        }

        if (!client.PlayerObject.TryGetComponent(out PlayerInventory inventory))
        {
            Debug.LogError($"Player object for client {senderClientId} does not have a PlayerInventory component.");
            return;
        }

        if (recipeIndex < 0 || recipeIndex >= craftingSystem.availableRecipes.Count)
        {
            Debug.LogError($"Invalid recipe index received from client {senderClientId}: {recipeIndex}");
            return;
        }

        CraftingRecipe recipe = craftingSystem.availableRecipes[recipeIndex];
        if (recipe == null)
        {
            Debug.LogError($"Recipe at index {recipeIndex} is null.");
            return;
        }

        // Call a stateless CraftItem method on the CraftingSystem.
        // This avoids race conditions and temporary state changes.
        // NOTE: This assumes CraftingSystem.CraftItem has been refactored to accept an inventory.
        bool success = craftingSystem.CraftItem(recipe, inventory);

        // Prepare to send the result back ONLY to the specific client who made the request.
        var clientRpcParams = new ClientRpcParams
        {
            Send = new ClientRpcSendParams
            {
                TargetClientIds = new[] { senderClientId }
            }
        };

        CraftItemResultClientRpc(success, recipe.recipeName, clientRpcParams);
    }

    /// <summary>
    /// Client RPC to provide feedback on the crafting attempt to the requesting client.
    /// </summary>
    [ClientRpc]
    private void CraftItemResultClientRpc(bool success, string recipeName, ClientRpcParams clientRpcParams = default)
    {
        // This RPC is now only received by the target client, so no client ID check is needed.
        if (success)
        {
            Debug.Log($"Successfully crafted {recipeName} on client");
            if (craftEffect != null) craftEffect.Play();
            if (craftSound != null) audioSource.PlayOneShot(craftSound);

            // Example: HUDManager.Instance.ShowNotification("Crafting Success", $"You crafted {recipeName}!");
        }
        else
        {
            Debug.Log($"Failed to craft {recipeName} on client");
            // Example: HUDManager.Instance.ShowNotification("Crafting Failed", "You don't have the required materials.");
        }
    }
}
