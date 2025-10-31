using Unity.Netcode;
using System.Collections.Generic;
using System;
using UnityEngine;
using BumStorane.Items;

public class PlayerInventory : NetworkBehaviour
{
    public event Action<IReadOnlyList<ItemState>> OnInventoryChanged;
    
    [SerializeField] private int inventorySize = 20;
    
    private readonly NetworkList<ItemState> _items = new();
    
    public int InventorySize => inventorySize;

    #region Network Lifecycle
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            // Инициализируем инвентарь пустыми слотами на сервере
            for (int i = 0; i < inventorySize; i++)
            {
                _items.Add(new ItemState { ItemID = -1 });
            }
        }
        if (IsOwner)
        {
            _items.OnListChanged += OnListChanged;
        }
    }
    
    public override void OnNetworkDespawn()
    {
        if (IsOwner)
        {
            _items.OnListChanged -= OnListChanged;
        }
    }
    #endregion

    #region Public API
    public IReadOnlyList<ItemState> GetItems() => _items;
    
    public bool TryGetItemAtIndex(int index, out ItemState item)
    {
        if (index >= 0 && index < _items.Count)
        {
            item = _items[index];
            return true;
        }
        item = default;
        return false;
    }
    
    public ItemState GetItemAtIndex(int index)
    {
        if (index >= 0 && index < _items.Count)
        {
            return _items[index];
        }
        return new ItemState { ItemID = -1 };
    }

    public bool IsValidIndex(int index)
    {
        return index >= 0 && index < _items.Count;
    }
    #endregion

    #region Server Logic & RPCs

    // Этот метод вызывается другими серверными скриптами (например PlayerEquipment)
    public void SetItemAtIndexServer(int index, ItemState item)
    {
        if (!IsServer) return;
        if (IsValidIndex(index))
        {
            _items[index] = item;
        }
    }

    [ServerRpc]
    public void AddItemServerRpc(ItemState newItem)
    {
        // Логика стакинга или добавления в новый слот
        // TODO: Учесть maxStackSize из ItemSO
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].ItemID == newItem.ItemID)
            {
                ItemState updatedItem = _items[i];
                updatedItem.StackSize += newItem.StackSize;
                _items[i] = updatedItem;
                return;
            }
        }
        
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].ItemID == -1)
            {
                _items[i] = newItem;
                return;
            }
        }
        Debug.Log("Inventory is full on server.");
    }

    [ServerRpc]
    public void MoveItemServerRpc(int fromIndex, int toIndex)
    {
        if (!IsValidIndex(fromIndex) || !IsValidIndex(toIndex)) return;

        // Просто меняем местами
        ItemState fromItem = _items[fromIndex];
        ItemState toItem = _items[toIndex];

        _items[fromIndex] = toItem;
        _items[toIndex] = fromItem;
    }

    [ServerRpc]
    public void CombineItemsServerRpc(int sourceIndex, int targetIndex)
    {
        if (!IsValidIndex(sourceIndex) || !IsValidIndex(targetIndex)) return;

        ItemState sourceItem = _items[sourceIndex];
        ItemState targetItem = _items[targetIndex];

        // Пример: если предметы одинаковые, стакаем их
        if (sourceItem.ItemID == targetItem.ItemID)
        {
            // TODO: Учесть maxStackSize
            targetItem.StackSize += sourceItem.StackSize;
            _items[targetIndex] = targetItem;
            _items[sourceIndex] = new ItemState { ItemID = -1 }; // Очищаем исходный слот
        }
        // TODO: Добавить логику для рецептов крафта
    }
    
    [ServerRpc]
    public void UseItemServerRpc(int index)
    {
        if (index >= 0 && index < _items.Count)
        {
            ItemState item = _items[index];
            Debug.Log($"Using item at index {index} with ID {item.ItemID}");
            
            item.StackSize--;
            if (item.StackSize <= 0)
            {
                _items[index] = new ItemState { ItemID = -1 };
            }
            else
            {
                 _items[index] = item;
            }
        }
    }
    
    // Вызывается клиентом для потребления предмета
    public void ConsumeItem(int inventoryIndex)
    {
        if (!IsOwner) return;
        UseItemServerRpc(inventoryIndex);
    }

    #endregion

    private void OnListChanged(NetworkListEvent<ItemState> changeEvent)
    {
        OnInventoryChanged?.Invoke(_items);
    }
}
