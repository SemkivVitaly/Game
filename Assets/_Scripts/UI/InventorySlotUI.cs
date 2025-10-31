using UnityEngine;
using UnityEngine.UI;
using TMPro; // Use TextMeshPro
using BumStorane.Items;

/// <summary>
/// Controls the visual representation of a single item slot in the inventory.
/// </summary>
public class InventorySlotUI : MonoBehaviour
{
    [Header("UI Elements")]
    [Tooltip("The image component for displaying the item icon.")]
    [SerializeField] private Image itemIcon;
    [Tooltip("The text component for displaying the item quantity.")]
    [SerializeField] private TextMeshProUGUI itemQuantity;
    [Tooltip("The text component for displaying the item name.")]
    [SerializeField] private TextMeshProUGUI itemName;
    [Tooltip("The button component for handling slot clicks.")]
    [SerializeField] private Button slotButton;

    private int slotIndex;
    private ItemState currentItem;

    private void Start()
    {
        // Add click listener
        if (slotButton != null)
        {
            slotButton.onClick.AddListener(OnSlotClicked);
        }
    }

    public void SetSlotIndex(int index)
    {
        slotIndex = index;
    }

    /// <summary>
    /// Updates the visual state of the slot to represent a specific item.
    /// </summary>
    /// <param name="item">The item state to display.</param>
    /// <param name="database">The item database for retrieving item details.</param>
    public void UpdateItemSlot(ItemState item, ItemDatabase database)
    {
        currentItem = item;

        if (item.ItemID == -1)
        {
            ClearSlot();
        }
        else
        {
            // Display item
            if (itemIcon != null)
            {
                itemIcon.enabled = true;
                // TODO: Get item icon from database
                // itemIcon.sprite = database.GetItemIcon(item.ItemID);
            }

            if (itemQuantity != null)
            {
                itemQuantity.enabled = true;
                itemQuantity.text = item.StackSize.ToString();
            }

            if (itemName != null)
            {
                itemName.enabled = true;
                // TODO: Get item name from database
                // itemName.text = database.GetItemName(item.ItemID);
            }
        }
    }

    /// <summary>
    /// Clears the slot, making it appear empty.
    /// </summary>
    public void ClearSlot()
    {
        if (itemIcon != null) itemIcon.enabled = false;
        if (itemQuantity != null) itemQuantity.enabled = false;
        if (itemName != null) itemName.enabled = false;
    }

    private void OnSlotClicked()
    {
        // Handle slot click
        Debug.Log($"Slot {slotIndex} clicked with item {currentItem.ItemID}");
    }
}