using UnityEngine;
using BumStorane.Player;
using BumStorane.Items;

/// <summary>
/// Manages the consumption of items from the player's inventory.
/// Uses an interface-based approach for extensibility with different consumable types.
/// </summary>
public class ConsumableSystem : MonoBehaviour 
{ 
    // Using private fields with [SerializeField] is best practice for encapsulation.
    [Header("References")] 
    [SerializeField] private CharacterStats characterStats; 
    [SerializeField] private PlayerInventory playerInventory; 
    [SerializeField] private ItemDatabase itemDatabase; 

    // A constant for clarity, assuming ItemState is accessible or defined elsewhere.
    private const int EMPTY_ITEM_ID = -1; 

    /// <summary> 
    /// Consumes an item from a specific inventory slot. 
    /// </summary> 
    /// <param name="inventoryIndex">The index of the item in the player's inventory.</param> 
    public void ConsumeItem(int inventoryIndex) 
    { 
        // Centralized null checks for dependencies 
        if (playerInventory == null || characterStats == null || itemDatabase == null) 
        { 
            Debug.LogError("ConsumableSystem is missing critical references!"); 
            return; 
        } 

        ItemState itemState = playerInventory.GetItemAtIndex(inventoryIndex); 
        if (itemState.ItemID == EMPTY_ITEM_ID) 
        { 
            Debug.LogWarning("Attempted to consume an empty inventory slot."); 
            return; 
        } 

        ItemSO item = itemDatabase.GetItem(itemState.ItemID); 
        if (item == null) 
        { 
            // This indicates a data mismatch, which is a more serious error. 
            Debug.LogError($"Item with ID {itemState.ItemID} not found in database but exists in inventory!"); 
            return; 
        } 

        // The core improvement: Check if the item implements IConsumable. 
        // This removes the need for a long if/else if chain. 
        if (item is IConsumable consumable) 
        { 
            // The item itself now handles how it's consumed. 
            consumable.Consume(characterStats); 
            
            // Remove consumed item from inventory after applying effects. 
            playerInventory.RemoveItemServerRpc(inventoryIndex); 
        } 
        else 
        { 
            Debug.Log($"{item.itemName} is not a consumable item."); 
        } 
    } 
}