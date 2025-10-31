using UnityEngine;
using Unity.Netcode;
using BumStorane.Player;
using BumStorane.Items;

// Enforce dependencies at the editor level. This prevents NullReferenceExceptions
// and makes the class's requirements explicit.
[RequireComponent(typeof(CharacterStats))]
[RequireComponent(typeof(PlayerInventory))]
[RequireComponent(typeof(PlayerInteraction))]
[RequireComponent(typeof(PlayerModelVisuals))]
public class PlayerSetup : NetworkBehaviour
{
    // Using [SerializeField] with private fields is better for encapsulation
    // than public fields, while still allowing Inspector assignment.
    [Header("Player Components")]
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerInteraction playerInteraction;

    // NOTE: Camera management has been removed. A separate CameraController script
    // should be responsible for finding and following the local player. This decouples
    // the player prefab from the scene's camera setup.
    // Example: A CameraController could have a static event `OnLocalPlayerSpawned`
    // that this script invokes, passing its transform.

    public override void OnNetworkSpawn()
    {
        // This logic runs on all clients and the server when the object is spawned.
        if (IsOwner)
        {
            // Enable components that should only run for the local player who owns this object.
            playerInteraction.enabled = true;

            // The owner client tells the server to initialize its stats and inventory.
            // This ensures the setup is server-authoritative.
            InitializePlayerServerRpc();
        }
        else
        {
            // Disable components for remote players to save performance and prevent
            // them from processing local inputs.
            playerInteraction.enabled = false;
        }
    }

    [ServerRpc]
    private void InitializePlayerServerRpc()
    {
        // This method is executed on the server, but was invoked by the owner client.
        // This is the authoritative place to set initial stats and grant items.

        // Set initial stats
        characterStats.Health.Value = 100;
        characterStats.Hunger.Value = 100;
        characterStats.Thirst.Value = 100;
        characterStats.Energy.Value = 100;
        characterStats.Hygiene.Value = 80;

        // Add starting items to inventory
        AddStartingItems();
    }

    private void AddStartingItems()
    {
        // This helper method is now called from the ServerRpc, so it executes on the server.
        // Ensure we are on the server before proceeding, as a safety check.
        if (!IsServer) return;

        // Define starting items. Consider using ScriptableObjects for item definitions
        // to make this more scalable and data-driven.
        var foodItem = new ItemState { ItemID = 2, StackSize = 3, Durability = 100 };
        var toolItem = new ItemState { ItemID = 3, StackSize = 1, Durability = 100 };
        var junkItem = new ItemState { ItemID = 4, StackSize = 5, Durability = 100 };

        // Call the ServerRpc on the inventory component to add items.
        // Since this code is already running on the server, these RPCs will execute directly.
        playerInventory.AddItemServerRpc(foodItem);
        playerInventory.AddItemServerRpc(toolItem);
        playerInventory.AddItemServerRpc(junkItem);
    }

    // It's good practice to cache component references in Awake
    // to avoid repeated GetComponent calls if they were needed elsewhere.
    private void Awake()
    {
        // GetComponent is used here because RequireComponent guarantees they exist.
        characterStats = GetComponent<CharacterStats>();
        playerInventory = GetComponent<PlayerInventory>();
        playerInteraction = GetComponent<PlayerInteraction>();
    }
}