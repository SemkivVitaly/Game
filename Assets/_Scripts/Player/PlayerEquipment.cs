using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using BumStorane.Items;
using BumStorane.Player;

/// <summary>
/// Manages the player's equipped items over the network.
/// Handles equipping, unequipping, and notifying other systems of changes.
/// </summary>
[RequireComponent(typeof(CharacterStats), typeof(PlayerInventory))]
public class PlayerEquipment : NetworkBehaviour
{
    /// <summary>
    /// Invoked on all clients when an item in an equipment slot changes.
    /// Provides the new item state and the slot that was changed.
    /// </summary>
    public event Action<ItemState, EquipmentSlot> OnEquipmentChanged;

    /// <summary>
    /// A constant representing an empty item slot.
    /// </summary>
    public const int EMPTY_SLOT_ID = -1;

    // Using a readonly field initialized at declaration is safer and cleaner.
    private readonly NetworkList<ItemState> _equippedItems = new();
    
    // Cached components for performance.
    private CharacterStats _characterStats;
    private PlayerInventory _playerInventory;

    /// <summary>
    /// Provides read-only access to the list of equipped items.
    /// </summary>
    public IReadOnlyList<ItemState> EquippedItems => _equippedItems;

    private void Awake()
    {
        // Cache component references to avoid repeated GetComponent calls.
        _characterStats = GetComponent<CharacterStats>();
        _playerInventory = GetComponent<PlayerInventory>();
    }

    public override void OnNetworkSpawn()
    {
        // The server is responsible for initializing the list's state.
        if (IsServer)
        {
            InitializeEquipmentSlots();
        }

        // Subscribe to list changes to react to updates from the server.
        _equippedItems.OnListChanged += HandleEquipmentListChanged;
        
        // When a client connects late, the list is already populated.
        // We must manually trigger the update for all existing items on the client.
        if (!IsServer)
        {
            for (int i = 0; i < _equippedItems.Count; i++)
            {
                HandleEquipmentListChanged(new NetworkListEvent<ItemState>
                {
                    Type = NetworkListEvent<ItemState>.EventType.Value,
                    Index = i,
                    Value = _equippedItems[i]
                });
            }
        }
    }

    public override void OnNetworkDespawn()
    {
        // Always unsubscribe from events to prevent memory leaks and errors.
        _equippedItems.OnListChanged -= HandleEquipmentListChanged;
    }

    private void InitializeEquipmentSlots()
    {
        // Best practice: Add a 'COUNT' entry to the EquipmentSlot enum for a performant, reflection-free way to get the count.
        int slotCount = Enum.GetNames(typeof(EquipmentSlot)).Length;
        
        if (_equippedItems.Count == slotCount) return; // Already initialized

        _equippedItems.Clear();
        for (int i = 0; i < slotCount; i++)
        {
            _equippedItems.Add(new ItemState { ItemID = EMPTY_SLOT_ID });
        }
    }

    private void HandleEquipmentListChanged(NetworkListEvent<ItemState> changeEvent)
    {
        // Notify local systems (like UI and visualizers) about the change.
        var slot = (EquipmentSlot)changeEvent.Index;
        OnEquipmentChanged?.Invoke(changeEvent.Value, slot);

        // Stat recalculation must be server-authoritative to prevent cheating.
        // The CharacterStats component should then sync the final stats to clients via NetworkVariables.
        if (IsServer)
        {
            _characterStats.RecalculateStats();
        }
    }

    /// <summary>
    /// A client request to the server to equip an item from their inventory.
    /// This performs a robust swap between the inventory slot and the corresponding equipment slot.
    /// </summary>
    /// <param name="inventoryIndex">The index of the item in the PlayerInventory.</param>
    [ServerRpc]
    public void EquipItemServerRpc(int inventoryIndex)
    {
        // It's crucial to validate any data coming from a client.
        if (!_playerInventory.IsValidIndex(inventoryIndex))
        {
            Debug.LogError($"ServerRpc: Invalid inventory index {inventoryIndex} received from client {OwnerClientId}.");
            return;
        }

        ItemState itemToEquip = _playerInventory.GetItemAtIndex(inventoryIndex);
        if (itemToEquip.ItemID == EMPTY_SLOT_ID)
        {
            return; // Client tried to equip an empty slot.
        }

        // Get the item's scriptable object definition to determine its slot.
        ItemSO itemSO = _characterStats.itemDatabase.GetItem(itemToEquip.ItemID);
        if (itemSO is not ClothingSO clothingSO)
        {
            Debug.LogError($"Item with ID {itemToEquip.ItemID} is not a valid, equippable ClothingSO.");
            return;
        }
        
        EquipmentSlot targetSlot = clothingSO.equipmentSlot;
        int slotIndex = (int)targetSlot;

        // Get the item currently in the target slot.
        ItemState previouslyEquippedItem = _equippedItems[slotIndex];

        // Perform the swap:
        // 1. Place the new item into the equipment slot.
        _equippedItems[slotIndex] = itemToEquip;
        
        // 2. Place the previously equipped item (which could be an empty item) back into the inventory.
        // This atomic swap prevents any item loss, even if the inventory was full.
        // This assumes PlayerInventory has a server-callable method to set an item at an index.
        _playerInventory.SetItemAtIndexServer(inventoryIndex, previouslyEquippedItem);
    }
}
