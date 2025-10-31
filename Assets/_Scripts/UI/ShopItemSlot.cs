using UnityEngine;
using UnityEngine.UI;
using System;
using BumStorane.Items;
using TMPro;

public class ShopItemSlot : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemPriceText;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button sellButton;

    private ItemSO _itemSO;
    private Shop.ShopItem _shopData;
    private Action<ItemSO> _onBuyAction;
    private Action<ItemSO> _onSellAction;

    public void Initialize(ItemSO item, Shop.ShopItem shopData, Action<ItemSO> buyAction, Action<ItemSO> sellAction)
    {
        _itemSO = item;
        _shopData = shopData;
        _onBuyAction = buyAction;
        _onSellAction = sellAction;

        if (_itemSO != null)
        {
            itemIcon.sprite = _itemSO.icon;
            itemNameText.text = _itemSO.itemName;
            itemPriceText.text = $"Buy: ${_shopData.buyPrice}\nSell: ${_shopData.sellPrice}";
            itemIcon.enabled = _itemSO.icon != null;
        }

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(() => _onBuyAction?.Invoke(_itemSO));
        
        sellButton.onClick.RemoveAllListeners();
        sellButton.onClick.AddListener(() => _onSellAction?.Invoke(_itemSO));
    }

    public void Refresh(PlayerInventory playerInventory, int currentMoney)
    {
        if (_itemSO == null || playerInventory == null || _shopData == null)
        {
            buyButton.interactable = false;
            sellButton.interactable = false;
            return;
        }

        bool canAfford = currentMoney >= _shopData.buyPrice;

        bool hasItem = false;
        foreach (var itemState in playerInventory.GetItems())
        {
            if (itemState.ItemID == _itemSO.ID)
            {
                hasItem = true;
                break;
            }
        }

        buyButton.interactable = canAfford && _shopData.stock > 0;
        sellButton.interactable = hasItem;
    }
}
