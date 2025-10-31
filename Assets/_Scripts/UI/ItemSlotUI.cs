using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Using TextMeshPro for better performance and styling
using BumStorane.Items;

public class ItemSlotUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemCountText;
    [SerializeField] private TextMeshProUGUI itemNameText; // Optional, depending on UI design
    [SerializeField] private Button itemButton;
    [SerializeField] private Image selectionOutline; // A more robust way to show selection

    [Header("Visual Settings")]
    [SerializeField] private Color normalColor = Color.white;
    [SerializeField] private Color selectedColor = Color.yellow;

    public int SlotIndex { get; private set; } = -1;
    public ItemState CurrentItem { get; private set; }

    // Event for when this slot is clicked, passing itself for context.
    public event Action<ItemSlotUI> OnSlotClicked;

    private Image _buttonImage;

    private void Awake()
    {
        // Cache components for performance
        if (itemButton != null)
        {
            _buttonImage = itemButton.GetComponent<Image>();
            itemButton.onClick.AddListener(HandleClick);
        }
        else
        {
            Debug.LogWarning("ItemButton is not assigned in the inspector.", this);
        }

        // Ensure components are in a clean state initially
        ClearSlot();
    }

    /// <summary>
    /// Initializes the slot with its index. 
    /// This should be called by the parent UI controller (e.g., InventoryUI).
    /// </summary>
    public void Initialize(int slotIndex)
    {
        SlotIndex = slotIndex;
        gameObject.name = $"ItemSlot_{slotIndex}";
    }

    /// <summary>
    /// Updates the slot's visual representation based on the provided item data.
    /// </summary>
    /// <param name="item">The item to display. An item with ID -1 is considered an empty slot.</param>
    public void UpdateItemSlot(ItemState item)
    {
        CurrentItem = item;

        bool isEmpty = item.ItemID == -1;
        if (isEmpty)
        {
            ClearSlot();
        }
        else
        {
            // In a real implementation, get data from a ContentManager or ScriptableObject database
            // var itemData = ContentManager.Instance.GetItemData(item.ItemID);

            if (itemIcon != null)
            {
                itemIcon.enabled = true;
                // itemIcon.sprite = itemData.Icon;
            }

            if (itemCountText != null)
            {
                bool showCount = item.StackSize > 1;
                itemCountText.enabled = showCount;
                if(showCount) itemCountText.text = item.StackSize.ToString();
            }

            if (itemNameText != null)
            {
                itemNameText.enabled = true;
                // itemNameText.text = itemData.Name;
                itemNameText.text = $"Item {item.ItemID}"; // Placeholder
            }
        }
    }

    /// <summary>
    /// Resets the slot to its default empty state.
    /// </summary>
    public void ClearSlot()
    {
        CurrentItem = new ItemState { ItemID = -1, StackSize = 0 };
        if (itemIcon != null) itemIcon.enabled = false;
        if (itemCountText != null) itemCountText.enabled = false;
        if (itemNameText != null) itemNameText.enabled = false;
    }

    /// <summary>
    /// Visually selects the slot.
    /// </summary>
    public void Select()
    {
        if (selectionOutline != null)
        {
            selectionOutline.enabled = true;
        }
        else if (_buttonImage != null)
        {
            _buttonImage.color = selectedColor;
        }
    }

    /// <summary>
    /// Visually deselects the slot.
    /// </summary>
    public void Deselect()
    {
        if (selectionOutline != null)
        {
            selectionOutline.enabled = false;
        }
        else if (_buttonImage != null)
        {
            _buttonImage.color = normalColor;
        }
    }

    private void HandleClick()
    {
        // Inform listeners that this slot was clicked.
        // The parent InventoryUI controller will handle the logic.
        OnSlotClicked?.Invoke(this);
    }

    private void OnDestroy()
    {
        if (itemButton != null)
        {
            itemButton.onClick.RemoveListener(HandleClick);
        }
    }
}