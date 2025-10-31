using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;
using TMPro; // Use TextMeshPro
using System.Collections.Generic;
using BumStorane.Player;
using BumStorane.Items;

public class CharacterSheetUI : MonoBehaviour
{
    // Best Practice: Use const for keys and formats for maintainability.
    private const string CHARACTER_NAME_KEY = "CharacterName";
    private const string STAT_FORMAT = "{0}: {1}/{2}";
    private const string SKILL_FORMAT = "{0}: {1}";
    private const string EXP_FORMAT = "Опыт: {0}/{1}";

    [Header("UI Elements")]
    [SerializeField] private GameObject characterSheetPanel;
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI hungerText;
    [SerializeField] private TextMeshProUGUI thirstText;
    [SerializeField] private TextMeshProUGUI energyText;
    [SerializeField] private TextMeshProUGUI hygieneText;
    [SerializeField] private TextMeshProUGUI bladderText;
    [SerializeField] private TextMeshProUGUI bowelsText;

    [Header("Skills")]
    [SerializeField] private TextMeshProUGUI cookingSkillText;
    [SerializeField] private TextMeshProUGUI craftingSkillText;
    [SerializeField] private TextMeshProUGUI survivalSkillText;
    [SerializeField] private TextMeshProUGUI cookingExpText;
    [SerializeField] private TextMeshProUGUI craftingExpText;
    [SerializeField] private TextMeshProUGUI survivalExpText;

    [Header("Equipment Slots")]
    [SerializeField] private EquipmentSlotUI headSlot;
    [SerializeField] private EquipmentSlotUI chestSlot;
    [SerializeField] private EquipmentSlotUI pantsSlot;
    [SerializeField] private EquipmentSlotUI backpackSlot;
    [SerializeField] private EquipmentSlotUI rightHandSlot;
    [SerializeField] private EquipmentSlotUI leftHandSlot;
    [SerializeField] private EquipmentSlotUI rightFootSlot;
    [SerializeField] private EquipmentSlotUI leftFootSlot;

    // MODIFICATION: References are now private and set via an Initialize method.
    private CharacterStats _characterStats;
    private PlayerSkills _playerSkills;
    private PlayerEquipment _playerEquipment;

    private void Awake()
    {
        // Fail-fast: Ensure panel is assigned to prevent null refs later.
        if (characterSheetPanel == null)
        {
            Debug.LogError("CharacterSheetPanel is not assigned in the Inspector!", this);
            enabled = false; // Disable script if critical components are missing.
            return;
        }
        characterSheetPanel.SetActive(false);
    }

    private void OnDisable()
    {
        // CRITICAL: Unsubscribe from events to prevent memory leaks and errors.
        UnsubscribeFromEvents();
    }

    /// <summary>
    /// Initializes the character sheet with the target player's data components.
    /// </summary>
    public void Initialize(CharacterStats stats, PlayerSkills skills, PlayerEquipment equipment)
    {
        // Unsubscribe from any previous target's events first.
        UnsubscribeFromEvents();
        _characterStats = stats;
        _playerSkills = skills;
        _playerEquipment = equipment;
        // Subscribe to new target's events.
        SubscribeToEvents();
        // Perform a full refresh of the UI with initial data.
        UpdateAllUI();
    }

    private void SubscribeToEvents()
    {
        if (_characterStats != null)
        {
            _characterStats.Health.OnValueChanged += OnHealthChanged;
            _characterStats.Hunger.OnValueChanged += OnHungerChanged;
            _characterStats.Thirst.OnValueChanged += OnThirstChanged;
            _characterStats.Energy.OnValueChanged += OnEnergyChanged;
            _characterStats.Hygiene.OnValueChanged += OnHygieneChanged;
            _characterStats.BladderNeed.OnValueChanged += OnBladderChanged;
            _characterStats.BowelsNeed.OnValueChanged += OnBowelsChanged;
        }

        if (_playerSkills != null)
        {
            _playerSkills.Skills.OnListChanged += OnSkillsChanged;
        }

        if (_playerEquipment != null)
        {
            _playerEquipment.EquippedItems.OnListChanged += OnEquipmentChanged;
        }
    }

    private void UnsubscribeFromEvents()
    {
        if (_characterStats != null)
        {
            _characterStats.Health.OnValueChanged -= OnHealthChanged;
            _characterStats.Hunger.OnValueChanged -= OnHungerChanged;
            _characterStats.Thirst.OnValueChanged -= OnThirstChanged;
            _characterStats.Energy.OnValueChanged -= OnEnergyChanged;
            _characterStats.Hygiene.OnValueChanged -= OnHygieneChanged;
            _characterStats.BladderNeed.OnValueChanged -= OnBladderChanged;
            _characterStats.BowelsNeed.OnValueChanged -= OnBowelsChanged;
        }

        if (_playerSkills != null)
        {
            _playerSkills.Skills.OnListChanged -= OnSkillsChanged;
        }

        if (_playerEquipment != null)
        {
            _playerEquipment.EquippedItems.OnListChanged -= OnEquipmentChanged;
        }
    }

    public void ShowCharacterSheet()
    {
        characterSheetPanel.SetActive(true);
        UpdateAllUI();
    }

    public void HideCharacterSheet()
    {
        characterSheetPanel.SetActive(false);
    }

    public void ToggleCharacterSheet()
    {
        if (characterSheetPanel.activeSelf)
        {
            HideCharacterSheet();
        }
        else
        {
            ShowCharacterSheet();
        }
    }

    private void UpdateAllUI()
    {
        UpdateStats();
        UpdateSkills();
        UpdateEquipment();
    }

    private void UpdateStats()
    {
        if (characterNameText != null)
        {
            characterNameText.text = PlayerPrefs.GetString(CHARACTER_NAME_KEY, "Player");
        }

        if (_characterStats == null) return;

        // Using helper methods to reduce code duplication
        UpdateStatText(healthText, "Здоровье", _characterStats.Health.Value, 100);
        UpdateStatText(hungerText, "Голод", Mathf.RoundToInt(_characterStats.Hunger.Value), 100);
        UpdateStatText(thirstText, "Жажда", Mathf.RoundToInt(_characterStats.Thirst.Value), 100);
        UpdateStatText(energyText, "Энергия", Mathf.RoundToInt(_characterStats.Energy.Value), 100);
        UpdateStatText(hygieneText, "Гигиена", Mathf.RoundToInt(_characterStats.Hygiene.Value), 100);
        UpdateStatText(bladderText, "Мочевой пузырь", Mathf.RoundToInt(_characterStats.BladderNeed.Value), 100);
        UpdateStatText(bowelsText, "Кишечник", Mathf.RoundToInt(_characterStats.BowelsNeed.Value), 100);
    }

    private void UpdateSkills()
    {
        if (_playerSkills == null) return;
        if (_playerSkills.Skills.Count < (int)SkillType.Survival + 1) return; // Wait for initialization

        // Using helper methods to reduce code duplication
        UpdateSkillText(cookingSkillText, "Кулинария", _playerSkills.GetSkillLevel(SkillType.Cooking));
        UpdateSkillText(craftingSkillText, "Ремесло", _playerSkills.GetSkillLevel(SkillType.Crafting));
        UpdateSkillText(survivalSkillText, "Выживание", _playerSkills.GetSkillLevel(SkillType.Survival));

        UpdateExpText(cookingExpText, _playerSkills.GetSkillExperience(SkillType.Cooking), PlayerSkills.GetExperienceForNextLevel(_playerSkills.GetSkillLevel(SkillType.Cooking)));
        UpdateExpText(craftingExpText, _playerSkills.GetSkillExperience(SkillType.Crafting), PlayerSkills.GetExperienceForNextLevel(_playerSkills.GetSkillLevel(SkillType.Crafting)));
        UpdateExpText(survivalExpText, _playerSkills.GetSkillExperience(SkillType.Survival), PlayerSkills.GetExperienceForNextLevel(_playerSkills.GetSkillLevel(SkillType.Survival)));
    }

    private void UpdateEquipment()
    {
        if (_playerEquipment == null) return;

        // Update each equipment slot
        UpdateEquipmentSlot(headSlot, EquipmentSlot.Head);
        UpdateEquipmentSlot(chestSlot, EquipmentSlot.Chest);
        UpdateEquipmentSlot(pantsSlot, EquipmentSlot.Legs);
        UpdateEquipmentSlot(backpackSlot, EquipmentSlot.Backpack);
        UpdateEquipmentSlot(rightHandSlot, EquipmentSlot.RightHand);
        UpdateEquipmentSlot(leftHandSlot, EquipmentSlot.LeftHand);
        UpdateEquipmentSlot(rightFootSlot, EquipmentSlot.RightFoot);
        UpdateEquipmentSlot(leftFootSlot, EquipmentSlot.LeftFoot);
    }

    private void UpdateEquipmentSlot(EquipmentSlotUI slotUI, EquipmentSlot slotType)
    {
        int slotIndex = (int)slotType;
        if (slotIndex < _playerEquipment.EquippedItems.Count)
        {
            ItemState itemState = _playerEquipment.EquippedItems[slotIndex];
            slotUI?.SetItem(itemState);
        }
    }

    // Helper methods to reduce code duplication
    private void UpdateStatText(TextMeshProUGUI textElement, string statName, int currentValue, int maxValue)
    {
        if (textElement != null)
        {
            textElement.text = string.Format(STAT_FORMAT, statName, currentValue, maxValue);
        }
    }

    private void UpdateStatText(TextMeshProUGUI textElement, string statName, float currentValue, float maxValue)
    {
        if (textElement != null)
        {
            textElement.text = string.Format(STAT_FORMAT, statName, Mathf.RoundToInt(currentValue), Mathf.RoundToInt(maxValue));
        }
    }

    private void UpdateSkillText(TextMeshProUGUI textElement, string skillName, int level)
    {
        if (textElement != null)
        {
            textElement.text = string.Format(SKILL_FORMAT, skillName, level);
        }
    }

    private void UpdateExpText(TextMeshProUGUI textElement, int currentExp, int expForNext)
    {
        if (textElement != null)
        {
            textElement.text = string.Format(EXP_FORMAT, currentExp, expForNext);
        }
    }

    #region Event Handlers
    // Stats event handlers
    private void OnHealthChanged(float previousValue, float newValue) => UpdateStatText(healthText, "Здоровье", (int)newValue, 100);
    private void OnHungerChanged(float previousValue, float newValue) => UpdateStatText(hungerText, "Голод", Mathf.RoundToInt(newValue), 100);
    private void OnThirstChanged(float previousValue, float newValue) => UpdateStatText(thirstText, "Жажда", Mathf.RoundToInt(newValue), 100);
    private void OnEnergyChanged(float previousValue, float newValue) => UpdateStatText(energyText, "Энергия", Mathf.RoundToInt(newValue), 100);
    private void OnHygieneChanged(float previousValue, float newValue) => UpdateStatText(hygieneText, "Гигиена", Mathf.RoundToInt(newValue), 100);
    private void OnBladderChanged(float previousValue, float newValue) => UpdateStatText(bladderText, "Мочевой пузырь", Mathf.RoundToInt(newValue), 100);
    private void OnBowelsChanged(float previousValue, float newValue) => UpdateStatText(bowelsText, "Кишечник", Mathf.RoundToInt(newValue), 100);

    // Skills event handler
    private void OnSkillsChanged(NetworkListEvent<SkillData> changeEvent) => UpdateSkills();

    // Equipment event handler
    private void OnEquipmentChanged(NetworkListEvent<ItemState> changeEvent) => UpdateEquipment();
    #endregion
}

// UI component for equipment slots
public class EquipmentSlotUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private Button slotButton;

    private ItemState currentItem;

    private void Start()
    {
        if (slotButton != null)
        {
            slotButton.onClick.AddListener(OnSlotClicked);
        }
    }

    private void OnDestroy()
    {
        if (slotButton != null)
        {
            slotButton.onClick.RemoveListener(OnSlotClicked);
        }
    }

    public void SetItem(ItemState item)
    {
        currentItem = item;

        if (item.ItemID == -1)
        {
            // Empty slot
            if (itemIcon != null)
            {
                itemIcon.gameObject.SetActive(false);
            }

            if (itemNameText != null)
            {
                itemNameText.text = "Пусто";
            }
        }
        else
        {
            // Item in slot
            if (itemIcon != null)
            {
                itemIcon.gameObject.SetActive(true);
                // TODO: Set item icon
            }

            if (itemNameText != null)
            {
                // TODO: Get item name from database
                itemNameText.text = "Предмет";
            }
        }
    }

    private void OnSlotClicked()
    {
        // TODO: Implement equipment management
        Debug.Log("Equipment slot clicked");
    }
}
