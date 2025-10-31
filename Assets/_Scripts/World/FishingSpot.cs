using UnityEngine;
using Unity.Netcode;
using System.Collections;

// Assuming ItemState is a struct or class defined elsewhere that can be sent over the network.
// It should implement INetworkSerializable if it's a complex type.
/*
public struct ItemState : INetworkSerializable
{
    public int ItemID;
    public int StackSize;
    public int Durability;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref ItemID);
        serializer.SerializeValue(ref StackSize);
        serializer.SerializeValue(ref Durability);
    }
}
*/

public class FishingSpot : NetworkBehaviour, IInteractable
{
    [Header("Fishing Settings")]
    [SerializeField] private float respawnTime = 30f;

    [Header("Loot Table")]
    [SerializeField] private int[] possibleFishIDs = { 100, 101, 102, 103 }; // Example fish item IDs

    [Header("Effects")]
    [SerializeField] private ParticleSystem waterEffect;

    // NetworkVariable is the source of truth for the fishing spot's state.
    // The server writes to it, and clients read from it.
    private readonly NetworkVariable<bool> _hasFish = new(true, NetworkVariableReadPermission.Everyone);

    #region Unity & Netcode Lifecycle

    public override void OnNetworkSpawn()
    {
        // Subscribe to state changes to trigger visual effects on all clients.
        _hasFish.OnValueChanged += OnFishStateChanged;

        // Ensure the initial visual state is correct when the object spawns.
        HandleVisualState(_hasFish.Value);
    }

    public override void OnNetworkDespawn()
    {
        // Unsubscribe to prevent memory leaks.
        _hasFish.OnValueChanged -= OnFishStateChanged;
    }

    #endregion

    #region IInteractable Implementation

    public string GetInteractionPrompt()
    {
        // The prompt is always up-to-date because it reads from the synchronized NetworkVariable.
        return _hasFish.Value ? "Fish Here" : "No Fish Available";
    }

    public void Interact(PlayerInteraction interactor)
    {
        // A client calls this method, which then sends a request to the server.
        RequestFishServerRpc();
    }

    #endregion

    #region Server-Authoritative Logic

    [ServerRpc(RequireOwnership = false)]
    private void RequestFishServerRpc(ServerRpcParams rpcParams = default)
    {
        // --- This logic ONLY runs on the SERVER ---

        // 1. Validate the request.
        if (!_hasFish.Value) return;

        // 2. Update the authoritative state. This change will be automatically sent to all clients.
        _hasFish.Value = false;

        // 3. Grant the item to the player who made the request.
        var clientId = rpcParams.Receive.SenderClientId;
        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client))
        {
            if (client.PlayerObject != null && client.PlayerObject.TryGetComponent<PlayerInventory>(out var inventory))
            {
                int fishID = possibleFishIDs[Random.Range(0, possibleFishIDs.Length)];
                var caughtFish = new ItemState
                {
                    ItemID = fishID,
                    StackSize = 1,
                    Durability = 100
                };

                // Call the server-side method directly on the inventory component.
                inventory.AddItem(caughtFish);
                Debug.Log($"Server: Gave fish {fishID} to client {clientId}");
            }
        }

        // 4. Start the respawn timer coroutine on the server.
        StartCoroutine(RespawnFishCoroutine());
    }

    private IEnumerator RespawnFishCoroutine()
    {
        yield return new WaitForSeconds(respawnTime);
        _hasFish.Value = true;
    }

    #endregion

    #region Client-Side Visuals

    private void OnFishStateChanged(bool previousValue, bool newValue)
    {
        HandleVisualState(newValue);

        // If the state changed from true (has fish) to false (no fish), play the effect.
        if (previousValue && !newValue)
        {
            if (waterEffect != null)
            {
                waterEffect.Play();
            }
        }
    }

    private void HandleVisualState(bool hasFish)
    {
        // This is a good place to toggle any other visual indicators,
        // e.g., hiding a fish model or changing the water color.
    }

    #endregion
}