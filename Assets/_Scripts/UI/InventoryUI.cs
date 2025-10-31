using UnityEngine;
using System.Collections.Generic;
using BumStorane.Items;

/// <summary>
/// Manages the main inventory UI panel, including creating and updating item slots.
/// </summary>
public class InventoryUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("The parent panel for the entire inventory UI.")]
    [SerializeField] private GameObject inventoryPanel;
    [Tooltip("The transform that will contain the instantiated item slots.")]
    [SerializeField] private Transform itemSlotContainer;
    [Tooltip("The prefab for a single item slot.")]
    [SerializeField] private GameObject itemSlotPrefab;
    
    [Header("Data References")]
    [Tooltip("Reference to the player's inventory data provider.")]
    [SerializeField] private PlayerInventory playerInventory;
    [Tooltip("Reference to the item database for retrieving item details.")]
    [SerializeField] private ItemDatabase itemDatabase;
    
    private List<InventorySlotUI> _itemSlots = new List<InventorySlotUI>();
    private bool _isInitialized = false;

    private void Start()
    {
        InitializeInventoryUI();
    }

    private void OnEnable()
    {
        if (!_isInitialized) return;
        
        // Subscribe to events when the UI is enabled
        if (playerInventory != null)
        {
            playerInventory.OnInventoryChanged += UpdateInventoryUI;
        }
        
        // Ensure UI is up-to-date when re-enabled
        if (playerInventory != null)
        {
            UpdateInventoryUI(playerInventory.GetItems());
        }
    }

    private void OnDisable()
    {
        // Unsubscribe when the UI is disabled to prevent unnecessary updates
        if (playerInventory != null)
        {
            playerInventory.OnInventoryChanged -= UpdateInventoryUI;
        }
    }

    /// <summary>
    /// Instantiates the UI slots based on inventory size.
    /// </summary>
    private void InitializeInventoryUI()
    {
        if (itemSlotContainer == null || itemSlotPrefab == null || playerInventory == null)
        {
            Debug.LogError("InventoryUI is missing required references!");
            return;
        }

        // Clear any existing slots from design time
        foreach (Transform child in itemSlotContainer)
        {
            Destroy(child.gameObject);
        }
        
        _itemSlots.Clear();

        // Create item slots based on inventory size
        for (int i = 0; i < playerInventory.InventorySize; i++)
        {
            GameObject slotObject = Instantiate(itemSlotPrefab, itemSlotContainer);
            InventorySlotUI slotUI = slotObject.GetComponent<InventorySlotUI>();
            
            if (slotUI != null)
            {
                slotUI.SetSlotIndex(i);
                _itemSlots.Add(slotUI);
            }
            else
            {
                Debug.LogError($"Item Slot Prefab is missing the {nameof(InventorySlotUI)} component!");
            }
        }
        
        _isInitialized = true;
        
        // Re-invoke OnEnable logic after initialization
        OnEnable();
        inventoryPanel.SetActive(false);
    }

    /// <summary>
    /// Updates all inventory slots with the latest item data.
    /// Triggered by the OnInventoryChanged event.
    /// </summary>
    private void UpdateInventoryUI(IReadOnlyList<ItemState> items)
    {
        if (items == null) return;
        
        for (int i = 0; i < _itemSlots.Count; i++)
        {
            if (i < items.Count)
            {
                _itemSlots[i].UpdateItemSlot(items[i], itemDatabase);
            }
            else
            {
                // If inventory size changes or data is sparse, clear the slot
                _itemSlots[i].ClearSlot();
            }
        }
    }

    /// <summary>
    /// Toggles the visibility of the inventory panel.
    /// </summary>
    public void ToggleInventory()
    {
        if (inventoryPanel == null) return;
        
        bool isActive = !inventoryPanel.activeSelf;
        inventoryPanel.SetActive(isActive);
        
        // Optional: Update UI only when it becomes active
        if (isActive && playerInventory != null)
        {
            UpdateInventoryUI(playerInventory.GetItems());
        }
    }
    
    /// <summary>
    /// Shows the inventory panel.
    /// </summary>
    public void ShowInventory()
    {
        inventoryPanel?.SetActive(true);
        if (playerInventory != null)
        {
            UpdateInventoryUI(playerInventory.GetItems());
        }
    }
    
    /// <summary>
    /// Hides the inventory panel.
    /// </summary>
    public void HideInventory()
    {
        inventoryPanel?.SetActive(false);
    }

    private void Update()
    {
        // A centralized InputManager is a more scalable solution for larger projects.
        if (Input.GetKeyDown(KeyCode.I))
        {
            ToggleInventory();
        }
    }
}
