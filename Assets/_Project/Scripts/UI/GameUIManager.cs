using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Netcode;
using System.Collections.Generic;

// Управляет игровым интерфейсом
public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }
    
    [Header("Player Stats UI")]
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI hungerText;
    [SerializeField] private TextMeshProUGUI thirstText;
    [SerializeField] private TextMeshProUGUI hygieneText;
    [SerializeField] private TextMeshProUGUI peeNeedText;
    [SerializeField] private TextMeshProUGUI poopNeedText;
    
    [Header("Restaurant Stats UI")]
    [SerializeField] private TextMeshProUGUI ratingText;
    [SerializeField] private TextMeshProUGUI popularityText;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI restaurantClassText;
    
    [Header("Clothing Status UI")]
    [SerializeField] private GameObject clothingStatusPanel;
    [SerializeField] private TextMeshProUGUI clothingStatusText;
    
    [Header("Quick Slots UI")]
    [SerializeField] private GameObject[] quickSlotPanels;
    [SerializeField] private Image[] quickSlotImages;
    [SerializeField] private TextMeshProUGUI[] quickSlotTexts;
    
    [Header("Map UI")]
    [SerializeField] private GameObject mapPanel;
    [SerializeField] private Transform npcContainer;
    [SerializeField] private GameObject npcMarkerPrefab;
    
    [Header("References")]
    [SerializeField] private CharacterStats characterStats;
    [SerializeField] private EquipmentManager equipmentManager;
    [SerializeField] private RestaurantManager restaurantManager;
    
    private Player localPlayer;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Start()
    {
        // Hide map panel by default
        if (mapPanel != null)
            mapPanel.SetActive(false);
    }
    
    private void Update()
    {
        UpdatePlayerStatsUI();
        UpdateRestaurantStatsUI();
        UpdateClothingStatusUI();
    }
    
    private void UpdatePlayerStatsUI()
    {
        if (characterStats == null)
        {
            FindLocalPlayer();
            return;
        }
        
        // Update health
        if (healthText != null)
        {
            healthText.text = $"Health: {characterStats.Health.Value}/{characterStats.MaxHealth.Value}";
        }
        
        // Update hunger
        if (hungerText != null)
        {
            hungerText.text = $"Hunger: {characterStats.Hunger.Value}/100";
        }
        
        // Update thirst
        if (thirstText != null)
        {
            thirstText.text = $"Thirst: {characterStats.Thirst.Value}/100";
        }
        
        // Update hygiene
        if (hygieneText != null)
        {
            hygieneText.text = $"Hygiene: {characterStats.Hygiene.Value}/100";
        }
        
        // Update pee need
        if (peeNeedText != null)
        {
            peeNeedText.text = $"Pee: {characterStats.PeeNeed.Value}/100";
        }
        
        // Update poop need
        if (poopNeedText != null)
        {
            poopNeedText.text = $"Poop: {characterStats.PoopNeed.Value}/100";
        }
    }
    
    private void UpdateRestaurantStatsUI()
    {
        if (restaurantManager == null) return;
        
        // Update rating
        if (ratingText != null)
        {
            ratingText.text = $"Rating: {restaurantManager.GetRating()}";
        }
        
        // Update popularity
        if (popularityText != null)
        {
            popularityText.text = $"Popularity: {restaurantManager.GetPopularity()}";
        }
        
        // Update money
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${restaurantManager.GetMoney()}";
        }
        
        // Update restaurant class
        if (restaurantClassText != null)
        {
            restaurantClassText.text = $"Class: {restaurantManager.GetRestaurantClass()}";
        }
    }
    
    private void UpdateClothingStatusUI()
    {
        if (equipmentManager == null || clothingStatusPanel == null || clothingStatusText == null) return;
        
        // Проверяем состояние всей экипировки
        var equippedClothing = equipmentManager.GetEquippedClothing();
        bool hasDirtyClothing = false;
        bool hasTornClothing = false;
        
        foreach (var clothingId in equippedClothing)
        {
            if (equipmentManager.IsClothingDirty(clothingId)) hasDirtyClothing = true;
            if (equipmentManager.IsClothingTorn(clothingId)) hasTornClothing = true;
        }
        
        // Показываем панель статуса одежды, если есть проблемы
        clothingStatusPanel.SetActive(hasDirtyClothing || hasTornClothing);
        
        if (hasDirtyClothing && hasTornClothing)
        {
            clothingStatusText.text = "Clothing: Dirty & Torn";
        }
        else if (hasDirtyClothing)
        {
            clothingStatusText.text = "Clothing: Dirty";
        }
        else if (hasTornClothing)
        {
            clothingStatusText.text = "Clothing: Torn";
        }
        else
        {
            // Нет проблем — скрыть панель
            clothingStatusPanel.SetActive(false);
        }
    }
    
    public void UpdateQuickSlots(InventorySlot[] slots)
    {
        if (quickSlotPanels == null || quickSlotImages == null || quickSlotTexts == null) return;
        
        for (int i = 0; i < Mathf.Min(quickSlotPanels.Length, slots.Length); i++)
        {
            if (slots[i].ItemID != -1)
            {
                quickSlotPanels[i].SetActive(true);
                
                // В реальной реализации здесь будет отображение иконки предмета
                if (quickSlotTexts[i] != null)
                {
                    quickSlotTexts[i].text = slots[i].Amount.ToString();
                }
            }
            else
            {
                quickSlotPanels[i].SetActive(false);
            }
        }
    }
    
    public void ToggleMap()
    {
        if (mapPanel == null) return;
        
        mapPanel.SetActive(!mapPanel.activeSelf);
        UpdateMap();
    }
    
    private void UpdateMap()
    {
        if (mapPanel == null || !mapPanel.activeSelf) return;
        
        // Очищаем текущие маркеры NPC
        foreach (Transform child in npcContainer)
        {
            Destroy(child.gameObject);
        }
        
        // В реальной реализации здесь будет логика отображения NPC на карте
        // Например, поиск всех NPC в сцене и создание для них маркеров
        /*
        NPC[] npcs = FindObjectsOfType<NPC>();
        foreach (var npc in npcs)
        {
            if (npcMarkerPrefab != null && npcContainer != null)
            {
                GameObject marker = Instantiate(npcMarkerPrefab, npcContainer);
                // Настройка позиции маркера на карте
                // ...
            }
        }
        */
    }
    
    private void FindLocalPlayer()
    {
        if (localPlayer == null)
        {
            localPlayer = Player.LocalInstance;
            if (localPlayer != null)
            {
                characterStats = localPlayer.Stats;
                equipmentManager = localPlayer.Equipment;
                restaurantManager = localPlayer.Restaurant;
            }
        }
    }
    
    // Методы для обработки событий UI
    public void OnMapButtonClicked()
    {
        ToggleMap();
    }
    
    public void OnInventoryButtonClicked()
    {
        // Открыть инвентарь
        // В реальной реализации здесь будет код для открытия инвентаря
    }
    
    public void OnCharacterButtonClicked()
    {
        // Открыть меню персонажа
        // В реальной реализации здесь будет код для открытия меню персонажа
    }
    
    public void OnRestaurantButtonClicked()
    {
        // Открыть меню ресторана
        // В реальной реализации здесь будет код для открытия меню ресторана
    }
    
    public void OnSettingsButtonClicked()
    {
        // Открыть настройки
        // В реальной реализации здесь будет код для открытия настроек
    }
}