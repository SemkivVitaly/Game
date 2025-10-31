using UnityEngine;
using Unity.Netcode;
using System.Collections.Generic;
using System.Linq;
using BumStorane.Items;

[RequireComponent(typeof(AudioSource))]
public class Shop : NetworkBehaviour, IInteractable
{
    [System.Serializable]
    public class ShopItem
    {
        public int itemID;
        public int buyPrice;
        public int sellPrice;
        public int stock;
    }

    [Header("Shop Settings")]
    [SerializeField] private string _shopName = "General Store";
    [SerializeField] private List<ShopItem> _initialInventory;

    [Header("Shop Components")]
    [SerializeField] private ParticleSystem _transactionEffect;
    [SerializeField] private AudioClip _transactionSound;

    private AudioSource _audioSource;
    private readonly Dictionary<int, ShopItem> _shopStock = new Dictionary<int, ShopItem>();

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        foreach (var item in _initialInventory)
        {
            if (!_shopStock.ContainsKey(item.itemID))
            {
                // Create a new instance to avoid modifying the ScriptableObject/asset directly
                _shopStock.Add(item.itemID, new ShopItem 
                { 
                    itemID = item.itemID, 
                    buyPrice = item.buyPrice, 
                    sellPrice = item.sellPrice, 
                    stock = item.stock 
                });
            }
        }
    }

    public IReadOnlyDictionary<int, ShopItem> GetStock() => _shopStock;

    public string GetInteractionPrompt()
    {
        return $"Shop at {_shopName}";
    }

    public void Interact(PlayerInteraction interactor)
    {
        // This method is called locally on the interacting client.
        // It should trigger the UI to open.
        Debug.Log($"Opening {_shopName} UI for player {interactor.OwnerClientId}");
        // Example: UIManager.Instance.OpenShopPanel(this, interactor.GetComponent<PlayerInventory>());
    }

    /// <summary>
    /// A client-side method to initiate a purchase request to the server.
    /// </summary>
    public void RequestToBuyItem(int itemID, PlayerInventory buyerInventory)
    {
        if (!buyerInventory.IsOwner) return; // Ensure only the owner can request to buy
        BuyItemServerRpc(itemID);
    }

    /// <summary>
    /// A client-side method to initiate a sell request to the server.
    /// </summary>
    public void RequestToSellItem(ItemState itemToSell, PlayerInventory sellerInventory)
    {
        if (!sellerInventory.IsOwner) return; // Ensure only the owner can request to sell
        SellItemServerRpc(itemToSell);
    }

    [ServerRpc(RequireOwnership = false)]
    private void BuyItemServerRpc(int itemID, ServerRpcParams rpcParams = default)
    {
        var clientId = rpcParams.Receive.SenderClientId;
        // In a real game, you would get the player's inventory and currency component here.
        // Player player = GetPlayerForClientId(clientId);

        if (!_shopStock.TryGetValue(itemID, out ShopItem shopItem))
        {
            Debug.LogError($"Client {clientId} tried to buy non-existent item ID: {itemID}");
            return;
        }

        if (shopItem.stock <= 0)
        {
            Debug.Log($"Purchase failed for client {clientId}: Item {itemID} is out of stock.");
            // Optionally, send a message back to the client UI about the failure.
            return;
        }

        // --- Server-Side Validation ---
        // bool playerHasEnoughMoney = player.Currency >= shopItem.buyPrice;
        // if (!playerHasEnoughMoney) { /* handle error */ return; }
        // if (!player.Inventory.HasSpace()) { /* handle error */ return; }

        // --- Process Transaction ---
        shopItem.stock--;
        // player.Currency -= shopItem.buyPrice;
        // ItemState newItem = new ItemState { ItemID = itemID, StackSize = 1, Durability = 100 };
        // player.Inventory.AddItem(newItem);

        Debug.Log($"Client {clientId} purchased item ID: {itemID}. Stock remaining: {shopItem.stock}");

        // Notify all clients to play visual/audio effects
        PlayTransactionEffectsClientRpc();
    }

    [ServerRpc(RequireOwnership = false)]
    private void SellItemServerRpc(ItemState itemToSell, ServerRpcParams rpcParams = default)
    {
        var clientId = rpcParams.Receive.SenderClientId;
        // Player player = GetPlayerForClientId(clientId);

        if (!_shopStock.TryGetValue(itemToSell.ItemID, out ShopItem shopItem))
        {
            Debug.LogError($"Client {clientId} tried to sell an item the shop doesn't buy: {itemToSell.ItemID}");
            return;
        }

        // --- Server-Side Validation ---
        // bool playerOwnsItem = player.Inventory.Contains(itemToSell);
        // if (!playerOwnsItem) { /* handle error (cheating attempt) */ return; }

        // --- Process Transaction ---
        shopItem.stock++;
        // player.Inventory.RemoveItem(itemToSell);
        // player.Currency += shopItem.sellPrice;

        Debug.Log($"Client {clientId} sold item ID: {itemToSell.ItemID}. Stock now: {shopItem.stock}");

        PlayTransactionEffectsClientRpc();
    }

    [ClientRpc]
    private void PlayTransactionEffectsClientRpc()
    {
        if (_transactionEffect != null)
            _transactionEffect.Play();

        if (_transactionSound != null)
            _audioSource.PlayOneShot(_transactionSound);
    }
}
