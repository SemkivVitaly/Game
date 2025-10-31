using UnityEngine;
using Unity.Netcode;
using System.Collections;
using System.Collections.Generic; // Required for List<T>

[RequireComponent(typeof(NetworkObject))]
public class ItemSpawner : NetworkBehaviour
{
    [Header("Configuration")]
    [SerializeField] private List<ItemData> possibleItems;
    [SerializeField] private float spawnInterval = 5.0f;
    [SerializeField] private int maxItems = 10;
    [SerializeField] private float spawnRadius = 2.0f;

    // NetworkVariable ensures this count is synchronized across the network and server-authoritative.
    private readonly NetworkVariable<int> _spawnedItemCount = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    private Coroutine _spawnRoutine;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;

        if (possibleItems == null || possibleItems.Count == 0)
        {
            Debug.LogWarning("ItemSpawner disabled: No possible items assigned.", this);
            enabled = false;
            return;
        }

        _spawnRoutine = StartCoroutine(SpawnItemsRoutine());
    }

    public override void OnNetworkDespawn()
    {
        if (_spawnRoutine != null)
        {
            StopCoroutine(_spawnRoutine);
            _spawnRoutine = null;
        }
    }

    private IEnumerator SpawnItemsRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (enabled && _spawnedItemCount.Value < maxItems)
            {
                SpawnRandomItem();
            }
        }
    }

    private void SpawnRandomItem()
    {
        ItemData itemToSpawn = possibleItems[Random.Range(0, possibleItems.Count)];
        if (itemToSpawn?.WorldPrefab == null)
        {
            Debug.LogError($"ItemData '{itemToSpawn?.ItemName}' has a null prefab.", this);
            return;
        }

        // Use Random.insideUnitCircle for a proper circular spawn area.
        Vector2 spawnCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPosition = transform.position + new Vector3(spawnCircle.x, 0, spawnCircle.y);

        GameObject itemObject = Instantiate(itemToSpawn.WorldPrefab, spawnPosition, Quaternion.identity);
        NetworkObject networkObject = itemObject.GetComponent<NetworkObject>();
        networkObject.Spawn(true);

        // Pass this spawner's ID to the item so it can report back when picked up.
        ItemPickup pickup = itemObject.GetComponent<ItemPickup>();
        if (pickup != null)
        {
            pickup.SetSpawnerId(this.NetworkObjectId);
        }

        _spawnedItemCount.Value++;
    }

    // This is a server-only method called by an item when it's successfully picked up.
    public void NotifyItemDespawned()
    {
        if (!IsServer) return;
        _spawnedItemCount.Value = Mathf.Max(0, _spawnedItemCount.Value - 1);
    }
}