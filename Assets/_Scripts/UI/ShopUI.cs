using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using BumStorane.Items;

public class ShopUI : MonoBehaviour
{
    [Header("UI Components")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private Transform itemContainer;
    [SerializeField] private GameObject itemSlotPrefab;

    [Header("References")]
    [Tooltip("Reference to the player's inventory component.")]
    [SerializeField] private PlayerInventory playerInventory;
    [Tooltip("Reference to the main UI manager for notifications.")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private ItemDatabase itemDatabase;

    private Shop currentShop;
    private readonly List<ShopItemSlot> spawnedSlots = new List<ShopItemSlot>();

    private void Awake()
    {
        if (playerInventory == null) playerInventory = FindObjectOfType<PlayerInventory>();
        if (uiManager == null) uiManager = FindObjectOfType<UIManager>();
        if (itemDatabase == null) itemDatabase = FindObjectOfType<ItemDatabase>();
        
        if (itemSlotPrefab == null)
            Debug.LogError("ItemSlotPrefab is not assigned in the ShopUI inspector!", this);
            
        shopPanel?.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerInventory != null) playerInventory.OnInventoryChanged += HandleInventoryChanged;
        if (RestaurantManager.Instance != null) RestaurantManager.Instance.OnMoneyChanged += HandleMoneyChanged;
    }

    private void OnDisable()
    {
        if (playerInventory != null) playerInventory.OnInventoryChanged -= HandleInventoryChanged;
        if (RestaurantManager.Instance != null) RestaurantManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
    }

    private void HandleInventoryChanged(IReadOnlyList<ItemState> items)
    {
        if (shopPanel != null && shopPanel.activeSelf)
        {
            RefreshShopView();
        }
    }

    private void HandleMoneyChanged(int newAmount)
    {
        if (shopPanel != null && shopPanel.activeSelf)
        {
            RefreshShopView();
        }
    }

    public void ShowShop(Shop shop)
    {
        if (shop == null) return;

        currentShop = shop;
        PopulateShop();
        shopPanel?.SetActive(true);
    }

    public void HideShop()
    {
        shopPanel?.SetActive(false);
        ClearShop();
        currentShop = null;
    }

    public void ToggleShop(Shop shop)
    {
        if (shopPanel == null || shop == null) return;

        bool isCurrentlyOpenForThisShop = shopPanel.activeSelf && currentShop == shop;
        if (isCurrentlyOpenForThisShop)
        {
            HideShop();
        }
        else
        {
            ShowShop(shop);
        }
    }

    private void PopulateShop()
    {
        ClearShop();
        if (currentShop == null || itemSlotPrefab == null || itemDatabase == null) return;

        var stock = currentShop.GetStock();
        if (stock == null) return;

        foreach (var shopItemData in stock.Values)
        {
            ItemSO itemSO = itemDatabase.GetItem(shopItemData.itemID);
            if (itemSO == null) continue;

            GameObject slotInstance = Instantiate(itemSlotPrefab, itemContainer);
            var shopItemSlot = slotInstance.GetComponent<ShopItemSlot>();
            if (shopItemSlot != null)
            {
                shopItemSlot.Initialize(itemSO, shopItemData, HandleBuyRequest, HandleSellRequest);
                spawnedSlots.Add(shopItemSlot);
            }
        }
        RefreshShopView();
    }

    private void ClearShop()
    {
        foreach (var slot in spawnedSlots)
        {
            if(slot != null)
                Destroy(slot.gameObject);
        }
        spawnedSlots.Clear();
    }

    private void HandleBuyRequest(ItemSO item)
    {
        if (currentShop == null || playerInventory == null || item == null) return;

        currentShop.RequestToBuyItem(item.ID, playerInventory);
    }

    private void HandleSellRequest(ItemSO item)
    {
        if (currentShop == null || playerInventory == null || item == null) return;

        ItemState itemToSell = playerInventory.GetItems().FirstOrDefault(invItem => invItem.ItemID == item.ID);

        if (itemToSell.ItemID != -1)
        {
            currentShop.RequestToSellItem(itemToSell, playerInventory);
        }
        else
        {
            if (uiManager != null) uiManager.ShowNotification("Sell Failed", "You do not have this item.");
        }
    }

    private void RefreshShopView()
    {
        int money = RestaurantManager.Instance != null ? RestaurantManager.Instance.Money : 0;
        foreach (var slot in spawnedSlots)
        {
            if(slot != null) slot.Refresh(playerInventory, money);
        }
    }
}
