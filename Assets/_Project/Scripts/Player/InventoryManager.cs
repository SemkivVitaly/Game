using UnityEngine;
using Unity.Netcode;
using System;
using System.Collections.Generic;

// Структура для одного слота инвентаря
public struct InventorySlot : INetworkSerializable, IEquatable<InventorySlot>
{
    public int ItemID; // -1 для пустого слота
    public int Amount;
    public ItemType ItemType;
    public ItemRarity Rarity;
    public Freshness Freshness; // Для продуктов
    public int Durability; // Для одежды и инструментов
    public int MaxDurability; // Для одежды и инструментов
    public int Cleanliness; // Для одежды
    public int MaxCleanliness; // Для одежды

    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
    {
        serializer.SerializeValue(ref ItemID);
        serializer.SerializeValue(ref Amount);
        serializer.SerializeValue(ref ItemType);
        serializer.SerializeValue(ref Rarity);
        serializer.SerializeValue(ref Freshness);
        serializer.SerializeValue(ref Durability);
        serializer.SerializeValue(ref MaxDurability);
        serializer.SerializeValue(ref Cleanliness);
        serializer.SerializeValue(ref MaxCleanliness);
    }

    public bool Equals(InventorySlot other)
    {
        return ItemID == other.ItemID && 
               Amount == other.Amount && 
               ItemType == other.ItemType && 
               Rarity == other.Rarity &&
               Freshness == other.Freshness &&
               Durability == other.Durability &&
               MaxDurability == other.MaxDurability &&
               Cleanliness == other.Cleanliness &&
               MaxCleanliness == other.MaxCleanliness;
    }
    
    // Проверить, можно ли стакать предметы
    public bool CanStackWith(InventorySlot other)
    {
        // Можно стакать только предметы одного типа и ID
        // Исключение: одежду и инструменты нельзя стакать из-за индивидуальных свойств
        if (ItemID == other.ItemID && 
            ItemType == other.ItemType && 
            ItemType != ItemType.Clothing && 
            ItemType != ItemType.Tool &&
            Freshness == other.Freshness)
        {
            return true;
        }
        return false;
    }
}

// Управляет инвентарем игрока
public class InventoryManager : NetworkBehaviour
{
    // NetworkList для синхронизации содержимого инвентаря
    public NetworkList<InventorySlot> slots;
    
    [SerializeField] private int inventorySize = 20;
    [SerializeField] private EquipmentManager equipmentManager;
    
    // События для UI
    public event Action<int, InventorySlot> OnSlotChanged;
    public event Action OnInventoryChanged;

    private void Awake()
    {
        // Инициализируем список с пустыми слотами
        slots = new NetworkList<InventorySlot>(
            new InventorySlot[inventorySize], 
            NetworkVariableReadPermission.Everyone, 
            NetworkVariableWritePermission.Server);
    }
    
    private void Start()
    {
        if (equipmentManager == null)
        {
            equipmentManager = GetComponent<EquipmentManager>();
        }
    }

    // Этот метод должен вызываться только на сервере
    public void AddItem(int itemId, int amount, ItemType itemType, ItemRarity rarity = ItemRarity.Common)
    {
        if (!IsServer) return;
        
        // Создаем новый слот
        InventorySlot newSlot = new InventorySlot
        {
            ItemID = itemId,
            Amount = amount,
            ItemType = itemType,
            Rarity = rarity,
            Freshness = Freshness.Fresh,
            Durability = 100,
            MaxDurability = 100,
            Cleanliness = 100,
            MaxCleanliness = 100
        };
        
        // Пытаемся добавить в существующий стак
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].ItemID == -1) continue; // Пропускаем пустые слоты
            
            if (slots[i].CanStackWith(newSlot))
            {
                var updatedSlot = slots[i];
                updatedSlot.Amount += amount;
                slots[i] = updatedSlot;
                OnSlotChanged?.Invoke(i, updatedSlot);
                OnInventoryChanged?.Invoke();
                return;
            }
        }
        
        // Если не нашли подходящий стак, ищем пустой слот
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].ItemID == -1)
            {
                slots[i] = newSlot;
                OnSlotChanged?.Invoke(i, newSlot);
                OnInventoryChanged?.Invoke();
                return;
            }
        }
        
        // Инвентарь полон
        Debug.Log("Inventory is full!");
    }

    [ServerRpc]
    public void MoveItemServerRpc(int fromSlotIndex, int toSlotIndex)
    {
        if (fromSlotIndex < 0 || fromSlotIndex >= slots.Count || 
            toSlotIndex < 0 || toSlotIndex >= slots.Count) return;

        // Логика перемещения/свапа предметов
        var fromSlot = slots[fromSlotIndex];
        var toSlot = slots[toSlotIndex];
        
        // Если оба слота пусты, ничего не делаем
        if (fromSlot.ItemID == -1 && toSlot.ItemID == -1) return;
        
        // Если целевой слот пуст, просто перемещаем
        if (toSlot.ItemID == -1)
        {
            slots[toSlotIndex] = fromSlot;
            slots[fromSlotIndex] = new InventorySlot { ItemID = -1 };
        }
        // Если предметы можно стакать, стакаем
        else if (fromSlot.CanStackWith(toSlot))
        {
            var updatedSlot = toSlot;
            updatedSlot.Amount += fromSlot.Amount;
            slots[toSlotIndex] = updatedSlot;
            slots[fromSlotIndex] = new InventorySlot { ItemID = -1 };
        }
        // Иначе свапаем
        else
        {
            slots[fromSlotIndex] = toSlot;
            slots[toSlotIndex] = fromSlot;
        }
        
        OnInventoryChanged?.Invoke();
    }
    
    [ServerRpc]
    public void SplitStackServerRpc(int slotIndex, int amount)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return;
        
        var slot = slots[slotIndex];
        if (slot.ItemID == -1 || slot.Amount <= 1) return;
        
        // Проверяем, что запрашиваемое количество меньше текущего
        if (amount >= slot.Amount) return;
        
        // Находим пустой слот
        int emptySlotIndex = -1;
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].ItemID == -1)
            {
                emptySlotIndex = i;
                break;
            }
        }
        
        if (emptySlotIndex == -1) return; // Нет пустых слотов
        
        // Разделяем стак
        var newSlot = slot;
        newSlot.Amount = amount;
        slots[emptySlotIndex] = newSlot;
        
        var updatedSlot = slot;
        updatedSlot.Amount -= amount;
        slots[slotIndex] = updatedSlot;
        
        OnInventoryChanged?.Invoke();
    }
    
    [ServerRpc]
    public void UseItemServerRpc(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return;
        
        var slot = slots[slotIndex];
        if (slot.ItemID == -1) return;
        
        // Логика использования предмета зависит от его типа
        switch (slot.ItemType)
        {
            case ItemType.Food:
                UseFood(slot);
                break;
            case ItemType.Clothing:
                EquipClothing(slotIndex, slot);
                return; // Не удаляем одежду из инвентаря при экипировке
            case ItemType.Tool:
                // Логика использования инструмента
                break;
        }
        
        // Уменьшаем количество или удаляем предмет
        if (slot.Amount > 1)
        {
            var updatedSlot = slot;
            updatedSlot.Amount--;
            slots[slotIndex] = updatedSlot;
        }
        else
        {
            slots[slotIndex] = new InventorySlot { ItemID = -1 };
        }
        
        OnInventoryChanged?.Invoke();
    }
    
    private void UseFood(InventorySlot foodSlot)
    {
        // Логика использования еды
        // Восстанавливаем голод, жажду и т.д.
        if (NetworkManager.Singleton.IsServer)
        {
            var playerStats = GetComponent<CharacterStats>();
            if (playerStats != null)
            {
                playerStats.IncreaseHungerServerRpc(20);
                playerStats.IncreaseThirstServerRpc(10);
                
                // Эффекты в зависимости от свежести
                switch (foodSlot.Freshness)
                {
                    case Freshness.Fresh:
                        playerStats.HealServerRpc(10);
                        break;
                    case Freshness.Aged:
                        // Нейтральный эффект
                        break;
                    case Freshness.Spoiled:
                        playerStats.TakeDamageServerRpc(5);
                        break;
                }
            }
        }
    }
    
    private void EquipClothing(int slotIndex, InventorySlot clothingSlot)
    {
        // Определяем слот для экипировки на основе ID предмета
        // В реальной реализации это будет определяться из данных предмета
        int equipmentSlotIndex = clothingSlot.ItemID % 8; // Простое распределение по слотам
        
        // Экипируем одежду
        if (equipmentManager != null)
        {
            equipmentManager.EquipItemServerRpc(equipmentSlotIndex, clothingSlot.ItemID);
            
            // Удаляем одежду из инвентаря
            slots[slotIndex] = new InventorySlot { ItemID = -1 };
        }
    }
    
    [ServerRpc]
    public void CombineItemsServerRpc(int slotIndex1, int slotIndex2)
    {
        if (slotIndex1 < 0 || slotIndex1 >= slots.Count || 
            slotIndex2 < 0 || slotIndex2 >= slots.Count) return;
            
        var slot1 = slots[slotIndex1];
        var slot2 = slots[slotIndex2];
        
        if (slot1.ItemID == -1 || slot2.ItemID == -1) return;
        
        // Логика комбинирования предметов
        // В реальной реализации здесь будет сложная логика рецептов
        var resultSlot = CombineTwoItems(slot1, slot2);
        
        if (resultSlot.ItemID != -1)
        {
            // Удаляем исходные предметы
            slots[slotIndex1] = new InventorySlot { ItemID = -1 };
            slots[slotIndex2] = new InventorySlot { ItemID = -1 };
            
            // Добавляем результат в первый свободный слот
            for (int i = 0; i < slots.Count; i++)
            {
                if (slots[i].ItemID == -1)
                {
                    slots[i] = resultSlot;
                    break;
                }
            }
            
            OnInventoryChanged?.Invoke();
        }
    }
    
    private InventorySlot CombineTwoItems(InventorySlot item1, InventorySlot item2)
    {
        // Простая логика комбинирования для примера
        // В реальной реализации это будет словарь рецептов
        
        // Если комбинируем два ингредиента, получаем еду
        if (item1.ItemType == ItemType.Ingredient && item2.ItemType == ItemType.Ingredient)
        {
            return new InventorySlot
            {
                ItemID = 100, // ID готового блюда
                Amount = 1,
                ItemType = ItemType.Food,
                Rarity = ItemRarity.Common,
                Freshness = Freshness.Fresh,
                Durability = 100,
                MaxDurability = 100,
                Cleanliness = 100,
                MaxCleanliness = 100
            };
        }
        
        // Если комбинируем инструмент и материал, ремонтируем инструмент
        if ((item1.ItemType == ItemType.Tool && item2.ItemType == ItemType.Ingredient) ||
            (item1.ItemType == ItemType.Ingredient && item2.ItemType == ItemType.Tool))
        {
            var toolSlot = item1.ItemType == ItemType.Tool ? item1 : item2;
            var materialSlot = item1.ItemType == ItemType.Tool ? item2 : item1;
            
            var repairedTool = toolSlot;
            repairedTool.Durability = Mathf.Min(repairedTool.MaxDurability, repairedTool.Durability + 30);
            
            return repairedTool;
        }
        
        // Если ничего не подошло, возвращаем пустой слот
        return new InventorySlot { ItemID = -1 };
    }
    
    // Получить количество предметов определенного типа
    public int GetItemCount(int itemId)
    {
        int count = 0;
        foreach (var slot in slots)
        {
            if (slot.ItemID == itemId)
            {
                count += slot.Amount;
            }
        }
        return count;
    }
    
    // Проверить, есть ли предмет в инвентаре
    public bool HasItem(int itemId)
    {
        return GetItemCount(itemId) > 0;
    }
    
    // Получить все слоты с определенным предметом
    public List<int> GetSlotsWithItem(int itemId)
    {
        List<int> slotIndices = new List<int>();
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i].ItemID == itemId)
            {
                slotIndices.Add(i);
            }
        }
        return slotIndices;
    }
}