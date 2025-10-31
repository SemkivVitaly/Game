using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro; // Use TextMeshPro for better text rendering
using BumStorane.Items;
using BumStorane.Player;

public class EquipmentUI : MonoBehaviour
{
    // This class is a simple data container, so public fields are acceptable.
    [System.Serializable]
    public class EquipmentSlotUI
    {
        public EquipmentSlot slotType;
        public Image slotIcon;
        public TextMeshProUGUI slotNameText; // Replaced legacy Text with TextMeshProUGUI
        public Button slotButton;
    }

    [Header("UI Components")]
    [Tooltip("The root panel for the equipment UI.")]
    [SerializeField] private GameObject equipmentPanel;
    [Tooltip("The list of all UI slot configurations.")]
    [SerializeField] private List<EquipmentSlotUI> equipmentSlots = new List<EquipmentSlotUI>();

    [Header("References")]
    [Tooltip("Reference to the player's equipment manager.")]
    [SerializeField] private PlayerEquipment playerEquipment;
    [Tooltip("Reference to the main UI manager.")]
    [SerializeField] private UIManager uiManager;

    private readonly Dictionary<EquipmentSlot, EquipmentSlotUI> _slotUIMap = new Dictionary<EquipmentSlot, EquipmentSlotUI>();

    private void Awake()
    {
        ValidateDependencies();
        InitializeSlotMap();
    }

    private void Start()
    {
        playerEquipment.OnEquipmentChanged += UpdateSingleSlotUI;
        InitializeAllSlots();
        equipmentPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (playerEquipment != null)
        {
            playerEquipment.OnEquipmentChanged -= UpdateSingleSlotUI;
        }
    }

    private void Update()
    {
        // For simple toggles, Update is fine. For complex input, consider a dedicated Input Manager.
        if (Input.GetKeyDown(KeyCode.E))
        {
            ToggleEquipment();
        }
    }

    private void ValidateDependencies()
    {
        if (playerEquipment == null)
        {
            Debug.LogError("PlayerEquipment reference is not set in the Inspector!", this);
        }
        if (uiManager == null)
        { 
            Debug.LogError("UIManager reference is not set in the Inspector!", this);
        }
        if (equipmentPanel == null)
        {
            Debug.LogError("EquipmentPanel reference is not set in the Inspector!", this);
        }
    }

    private void InitializeSlotMap()
    {
        foreach (var slotUI in equipmentSlots)
        {
            if (slotUI == null)
            {
                Debug.LogWarning("An item in the equipmentSlots list is null.", this);
                continue;
            }

            if (!_slotUIMap.ContainsKey(slotUI.slotType))
            {
                _slotUIMap[slotUI.slotType] = slotUI;
            }
            else
            {
                Debug.LogWarning($"Duplicate EquipmentSlotUI configuration for {slotUI.slotType}. Only the first one will be used.", this);
            }
        }
    }

    private void InitializeAllSlots()
    {
        foreach (var kvp in _slotUIMap)
        {
            EquipmentSlot slotType = kvp.Key;
            EquipmentSlotUI slotUI = kvp.Value;

            if (slotUI.slotButton != null)
            {
                // Add listener for click events
                slotUI.slotButton.onClick.AddListener(() => OnEquipmentSlotClicked(slotType));
            }

            if (slotUI.slotNameText != null)
            {
                slotUI.slotNameText.text = GetSlotDisplayName(slotType);
            }
        }
    }

    // This method is called by the OnEquipmentChanged event
    private void UpdateSingleSlotUI(ItemState item, EquipmentSlot slot)
    {
        if (_slotUIMap.TryGetValue(slot, out EquipmentSlotUI uiSlot))
        {
            // Assuming ItemState is a struct or class where an invalid item has an ID of -1 or is null.
            bool isSlotEmpty = item.ItemID == -1; 

            if (uiSlot.slotIcon != null)
            {
                uiSlot.slotIcon.enabled = !isSlotEmpty;
                if (!isSlotEmpty)
                {
                    // In a real implementation, you would load and set the sprite from an asset manager.
                    // uiSlot.slotIcon.sprite = ItemDatabase.GetItemSprite(item.ItemID);
                }
            }
        }
    }

    // This method is called when the panel is opened to ensure all slots are up-to-date.
    private void UpdateAllSlotsUI()
    {
        if (playerEquipment == null) return;

        foreach (EquipmentSlot slotType in System.Enum.GetValues(typeof(EquipmentSlot)))
        {
            ItemState item = playerEquipment.EquippedItems[(int)slotType];
            UpdateSingleSlotUI(item, slotType);
        }
    }

    private void OnEquipmentSlotClicked(EquipmentSlot slotType)
    {
        Debug.Log($"Equipment slot clicked: {slotType}");
        // Here you could open a context menu to unequip the item or view its details.
        // uiManager.ShowItemContextMenu(playerEquipment.GetItemInSlot(slotType));
    }

    public void ToggleEquipment()
    {
        bool isPanelActive = equipmentPanel.activeSelf;
        if (isPanelActive)
        {
            HideEquipment();
        }
        else
        {
            ShowEquipment();
        }
    }

    public void ShowEquipment()
    {
        equipmentPanel.SetActive(true);
        UpdateAllSlotsUI();
    }

    public void HideEquipment()
    {
        equipmentPanel.SetActive(false);
    }

    private string GetSlotDisplayName(EquipmentSlot slot)
    {
        // This could be replaced with a localization system for multi-language support.
        switch (slot)
        {
            case EquipmentSlot.Head: return "Head";
            case EquipmentSlot.Jacket: return "Jacket";
            case EquipmentSlot.Shirt: return "Shirt";
            case EquipmentSlot.Pants: return "Pants";
            case EquipmentSlot.Backpack: return "Backpack";
            case EquipmentSlot.RightHand: return "Right Hand";
            case EquipmentSlot.LeftHand: return "Left Hand";
            case EquipmentSlot.RightFoot: return "Right Foot";
            case EquipmentSlot.LeftFoot: return "Left Foot";
            default: return "Unknown";
        }
    }
}
