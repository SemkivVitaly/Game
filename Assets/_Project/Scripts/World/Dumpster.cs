using UnityEngine;
using Unity.Netcode;

// Пример интерактивного объекта - мусорный бак.
public class Dumpster : Interactable
{
    // Таблица лута
    public LootTable lootTable;

    public override void Interact(NetworkObject interactor)
    {
        if (!IsServer) return;
        
        if (!interactor.TryGetComponent<InventoryManager>(out var inventory))
        {
            return;
        }

        ItemData itemToGive = lootTable.GetRandomItem();
        if(itemToGive != null)
        {
            ItemType itemType = ItemType.Junk;
            if (itemToGive is ClothingItemData) itemType = ItemType.Clothing;
            else if (itemToGive is FoodData) itemType = ItemType.Food;
            inventory.AddItem(itemToGive.id, 1, itemType, itemToGive.rarity);
        }
    }
}