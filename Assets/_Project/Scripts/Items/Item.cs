// Этот скрипт будет на префабе предмета в мире.
using UnityEngine;
using Unity.Netcode;

public class Item : Interactable
{
    public ItemData itemData;

    // Этот метод будет вызван с сервера, когда игрок взаимодействует с предметом
    public override void Interact(NetworkObject interactor)
    {
        if (!IsServer) return;

        if (interactor.TryGetComponent<InventoryManager>(out var inventory))
        {
            ItemType itemType = ItemType.Junk;
            if (itemData is ClothingItemData) itemType = ItemType.Clothing;
            else if (itemData is FoodData) itemType = ItemType.Food;
            else if (itemData != null) itemType = itemType; // keep default

            inventory.AddItem(itemData.id, 1, itemType, itemData.rarity);
            // Уничтожаем объект в мире для всех клиентов
            NetworkObject.Despawn();
        }
    }
}