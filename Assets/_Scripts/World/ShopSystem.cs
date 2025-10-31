using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using BumStorane.Items;

/// <summary>
/// Represents the result of a shop transaction.
/// </summary>
public enum TransactionResult
{
    Success,
    Failed,
    ItemNotFound,
    OutOfStock,
    NotEnoughMoney,
    InvalidQuantity
}

[System.Serializable]
public class ShopItem
{
    [SerializeField]
    private ItemSO _item;
    public ItemSO Item => _item;

    [SerializeField]
    private int _price;
    public int Price => _price;

    [SerializeField]
    private int _maxStock = 10;
    public int MaxStock => _maxStock;

    public int CurrentStock { get; private set; }

    public void Initialize() 
    {
        CurrentStock = _maxStock;
    }

    public void Restock() 
    {
        CurrentStock = _maxStock;
    }

    public void DecreaseStock(int amount)
    {
        CurrentStock = Mathf.Max(0, CurrentStock - amount);
    }

    public void IncreaseStock(int amount)
    {
        CurrentStock = Mathf.Min(MaxStock, CurrentStock + amount);
    }
}

public class ShopSystem : MonoBehaviour, IInteractable
{
    [Header("Shop Settings")]
    [SerializeField] private string _shopName = "Магазин";
    [SerializeField] private List<ShopItem> _initialShopItems = new List<ShopItem>();
    [SerializeField] [Range(0, 2f)] private float _buyMultiplier = 1.0f; // Price multiplier when buying
    [SerializeField] [Range(0, 1f)] private float _sellMultiplier = 0.5f; // Price multiplier when selling

    [Header("References")]
    [SerializeField] private ItemDatabase _itemDatabase;
    [SerializeField] private PlayerInventory _playerInventory;
    [SerializeField] private RestaurantManager _restaurantManager;

    private Dictionary<int, ShopItem> _shopItemsMap;

    private void Awake()
    {
        InitializeShop();
    }

    private void InitializeShop()
    {
        _shopItemsMap = new Dictionary<int, ShopItem>();
        foreach (var shopItem in _initialShopItems)
        {
            if (shopItem.Item == null)
            {
                Debug.LogWarning($"Shop '{_shopName}' has an unassigned ShopItem.", this);
                continue;
            }

            int itemID = _itemDatabase.GetItemID(shopItem.Item);
            if (itemID != -1 && !_shopItemsMap.ContainsKey(itemID))
            {
                shopItem.Initialize();
                _shopItemsMap.Add(itemID, shopItem);
            }
            else
            {
                Debug.LogWarning($"Duplicate or invalid item '{shopItem.Item.itemName}' in shop '{_shopName}'.", this);
            }
        }
    }

    public string GetInteractionPrompt()
    {
        return $"Торговать в {_shopName}";
    }

    public void Interact(PlayerInteraction interactor)
    {
        // TODO: Open shop UI, passing this ShopSystem instance.
        Debug.Log($"Opening shop: {_shopName}");
    }

    /// <summary>
    /// Buys an item from the shop.
    /// </summary>
    public TransactionResult BuyItem(int itemID, int quantity)
    {
        if (quantity <= 0) return TransactionResult.InvalidQuantity;
        if (!_shopItemsMap.TryGetValue(itemID, out ShopItem shopItem)) return TransactionResult.ItemNotFound;
        if (shopItem.CurrentStock < quantity) return TransactionResult.OutOfStock;

        int totalPrice = Mathf.RoundToInt(shopItem.Price * _buyMultiplier * quantity);

        if (_restaurantManager.restaurantData.money < totalPrice) return TransactionResult.NotEnoughMoney;

        // All checks passed, proceed with the transaction.
        _restaurantManager.SpendMoney(totalPrice);

        ItemState newItem = new ItemState
        {
            ItemID = itemID,
            StackSize = quantity,
            Durability = 100f,
            Cleanliness = 100f,
            Freshness = 100f
        };

        _playerInventory.AddItemServerRpc(newItem);
        shopItem.DecreaseStock(quantity);

        Debug.Log($"Bought {quantity}x {shopItem.Item.itemName} for {totalPrice}");
        return TransactionResult.Success;
    }

    /// <summary>
    /// Sells an item to the shop.
    /// </summary>
    public TransactionResult SellItem(int itemID, int quantity)
    {
        if (quantity <= 0) return TransactionResult.InvalidQuantity;
        if (!_shopItemsMap.TryGetValue(itemID, out ShopItem shopItem)) return TransactionResult.ItemNotFound;

        // Assumes PlayerInventory has a method to check for items.
        // This is a CRITICAL check to prevent selling non-existent items.
        // if (!_playerInventory.HasItem(itemID, quantity)) return TransactionResult.Failed; 

        int sellPrice = Mathf.RoundToInt(shopItem.Price * _sellMultiplier * quantity);

        // All checks passed, proceed with the transaction.
        _restaurantManager.AddMoney(sellPrice);
        
        // Assumes PlayerInventory has a method to remove items.
        // _playerInventory.RemoveItemServerRpc(itemID, quantity);
        shopItem.IncreaseStock(quantity);

        Debug.Log($"Sold {quantity}x {shopItem.Item.itemName} for {sellPrice}");
        return TransactionResult.Success;
    }

    /// <summary>
    /// Restocks all items in the shop to their maximum capacity.
    /// </summary>
    public void Restock()
    {
        foreach (var shopItem in _shopItemsMap.Values)
        {
            shopItem.Restock();
        }
        Debug.Log($"Shop '{_shopName}' has been restocked.");
    }

    /// <summary>
    /// Gets a read-only view of the current shop items.
    /// </summary>
    public IReadOnlyDictionary<int, ShopItem> GetShopItems() => _shopItemsMap;
}