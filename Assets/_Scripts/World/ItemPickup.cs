using UnityEngine;
using Unity.Netcode;

[RequireComponent(typeof(NetworkObject))]
public class ItemPickup : NetworkBehaviour, IInteractable
{
    [Header("Item Data")]
    [SerializeField] private ItemData itemData;

    private string _interactionPrompt;
    private NetworkVariable<ulong> _spawnerId = new(writePerm: NetworkVariableWritePermission.Server);

    public override void OnNetworkSpawn()
    {
        if (itemData == null)
        {
            Debug.LogError("ItemPickup has no ItemData assigned! Despawning.", this);
            if (IsServer) NetworkObject.Despawn();
            return;
        }
        _interactionPrompt = $"Pick up {itemData.ItemName}";
    }

    // Called by the spawner on the server immediately after instantiation.
    public void SetSpawnerId(ulong spawnerId)
    {
        if (!IsServer) return;
        _spawnerId.Value = spawnerId;
    }

    // The client calls this RPC on the server to request a pickup.
    // RequireOwnership = false allows any client to call this, not just the owner (which is the server).
    [ServerRpc(RequireOwnership = false)]
    public void RequestPickupServerRpc(ServerRpcParams rpcParams = default)
    {
        ulong senderClientId = rpcParams.Receive.SenderClientId;
        NetworkObject playerNetworkObject = NetworkManager.Singleton.SpawnManager.GetPlayerNetworkObject(senderClientId);
        if (playerNetworkObject == null) return;

        // Server-side validation (e.g., check distance, inventory space, etc.)
        // For simplicity, we assume the pickup is valid.

        PlayerInventory inventory = playerNetworkObject.GetComponent<PlayerInventory>();
        if (inventory != null)
        {
            ItemState itemState = new ItemState
            {
                ItemID = itemData.ID,
                StackSize = 1,
                Durability = itemData.DefaultDurability,
                Cleanliness = itemData.DefaultCleanliness,
                Freshness = itemData.DefaultFreshness
            };

            // Add to inventory (assuming this method exists and works)
            inventory.AddItem(itemState);

            // Notify the spawner that an item was removed.
            if (NetworkManager.Singleton.SpawnManager.SpawnedObjects.TryGetValue(_spawnerId.Value, out NetworkObject spawnerObject))
            {
                spawnerObject.GetComponent<ItemSpawner>()?.NotifyItemDespawned();
            }

            // Notify the specific client that pickup was successful to grant achievement.
            GrantAchievementClientRpc(new ClientRpcParams { Send = new ClientRpcSendParams { TargetClientIds = new[] { senderClientId } } });

            // Finally, despawn the item object across the network.
            NetworkObject.Despawn();
        }
    }

    [ClientRpc]
    private void GrantAchievementClientRpc(ClientRpcParams clientRpcParams = default)
    {
        // This code now only runs on the client that picked up the item.
        // AchievementManager.Instance?.OnItemPickedUp(itemData);
        Debug.Log($"Achievement for picking up {itemData.ItemName} granted!");
    }

    public string GetInteractionPrompt()
    {
        return _interactionPrompt ?? "Pick up item";
    }

    public void Interact(PlayerInteraction playerInteraction)
    {
        // Client requests the server to perform the pickup.
        RequestPickupServerRpc();
    }
}