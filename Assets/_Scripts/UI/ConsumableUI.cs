using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text;

// --- Refactored UI Class ---

public class ConsumableUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button consumeButton;
    [SerializeField] private TextMeshProUGUI itemInfoText;

    [Header("References")]
    [SerializeField] private ConsumableSystem consumableSystem;
    [SerializeField] private PlayerInventory playerInventory;

    private const int INVALID_INDEX = -1;
    private const string NO_ITEM_SELECTED_TEXT = "Select an item to consume.";
    private const string UNKNOWN_ITEM_TEXT = "Unknown Item";

    private readonly StringBuilder _infoTextBuilder = new StringBuilder(128);
    private int _selectedItemIndex = INVALID_INDEX;

    private void Awake()
    {
        ValidateDependencies();
    }

    private void OnEnable()
    {
        consumeButton?.onClick.AddListener(OnConsumeButtonClicked);
    }

    private void OnDisable()
    {
        consumeButton?.onClick.RemoveListener(OnConsumeButtonClicked);
    }

    /// <summary>
    /// Called from an external script when an inventory slot is selected.
    /// </summary>
    public void OnItemSelected(int inventoryIndex)
    {
        if (inventoryIndex < 0)
        {
            ResetUIState(NO_ITEM_SELECTED_TEXT);
            return;
        }

        ItemState itemState = playerInventory.GetItemAtIndex(inventoryIndex);
        if (itemState.ItemID == -1) // Assuming -1 is an empty/invalid item ID
        {
            ResetUIState(NO_ITEM_SELECTED_TEXT);
            return;
        }

        ItemData item = consumableSystem.itemDatabase.GetItem(itemState.ItemID);
        if (item == null)
        {
            ResetUIState(UNKNOWN_ITEM_TEXT);
            return;
        }

        _selectedItemIndex = inventoryIndex;
        UpdateUI(item);
    }

    private void OnConsumeButtonClicked()
    {
        if (_selectedItemIndex == INVALID_INDEX) return;

        // Re-fetch item to ensure it's still valid and consumable before acting.
        ItemState itemState = playerInventory.GetItemAtIndex(_selectedItemIndex);
        if (itemState.ItemID != -1)
        {
            ItemData item = consumableSystem.itemDatabase.GetItem(itemState.ItemID);
            if (item != null && item.IsConsumable())
            {
                consumableSystem.ConsumeItem(_selectedItemIndex);
            }
        }

        // Always reset the UI after a consume attempt.
        ResetUIState(NO_ITEM_SELECTED_TEXT);
    }

    /// <summary>
    /// Updates the UI display with information from the provided item.
    /// </summary>
    private void UpdateUI(ItemData item)
    {
        _infoTextBuilder.Clear();
        item.BuildDescription(_infoTextBuilder); // Polymorphic call
        itemInfoText.SetText(_infoTextBuilder);
        consumeButton.interactable = item.IsConsumable(); // Polymorphic call
    }

    /// <summary>
    /// Resets the UI to a default state with a specific message.
    /// </summary>
    private void ResetUIState(string message)
    {
        _selectedItemIndex = INVALID_INDEX;
        itemInfoText.text = message;
        if (consumeButton != null)
        {
            consumeButton.interactable = false;
        }
    }

    /// <summary>
    /// Checks for missing dependencies during development.
    /// </summary>
    private void ValidateDependencies()
    {
        if (consumeButton == null) Debug.LogError("ConsumableUI: Consume Button is not assigned.", this);
        if (itemInfoText == null) Debug.LogError("ConsumableUI: Item Info Text is not assigned.", this);
        if (consumableSystem == null) Debug.LogError("ConsumableUI: Consumable System is not assigned.", this);
        if (playerInventory == null) Debug.LogError("ConsumableUI: Player Inventory is not assigned.", this);
    }
}