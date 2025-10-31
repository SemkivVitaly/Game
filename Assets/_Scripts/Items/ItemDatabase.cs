using System.Collections.Generic;
using UnityEngine;
using BumStorane.Items;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Game/Item Database")]
public class ItemDatabase : ScriptableObject
{
    [SerializeField, Tooltip("The list of all items in the game. Do not modify IDs manually.")]
    public List<ItemSO> items = new List<ItemSO>();
    
    private Dictionary<int, ItemSO> _itemsByID;
    private Dictionary<ItemSO, int> _idsByItem;

    private void OnEnable()
    {
        BuildDatabase();
    }

    private void EnsureInitialized()
    {
        if (_itemsByID == null)
        {
            BuildDatabase();
        }
    }

    private void BuildDatabase()
    {
        _itemsByID = new Dictionary<int, ItemSO>(items.Count);
        _idsByItem = new Dictionary<ItemSO, int>(items.Count);
        
        foreach (var item in items)
        {
            if (item == null)
            {
                Debug.LogWarning($"[ItemDatabase] Found a null entry in the items list. Please clean up the database asset.", this);
                continue;
            }
            
            if (_itemsByID.ContainsKey(item.ID))
            {
                Debug.LogError($"[ItemDatabase] Duplicate ID '{item.ID}' found for item '{item.name}'. " +
                               $@"The existing item is '{_itemsByID[item.ID].name}'. Please ensure all item IDs are unique.", this);
                continue;
            }
            
            _itemsByID[item.ID] = item;
            _idsByItem[item] = item.ID;
        }
    }

    public ItemSO GetItem(int id)
    {
        EnsureInitialized();
        _itemsByID.TryGetValue(id, out ItemSO item);
        return item;
    }

    public bool TryGetItem(int id, out ItemSO item)
    {
        EnsureInitialized();
        return _itemsByID.TryGetValue(id, out item);
    }

    public int GetItemID(ItemSO item)
    {
        EnsureInitialized();
        if (item != null && _idsByItem.TryGetValue(item, out int id))
        {
            return id;
        }
        return -1; // Not found
    }

    public IReadOnlyCollection<ItemSO> GetAllItems()
    {
        EnsureInitialized();
        return _itemsByID.Values;
    }

    // Method stubs referenced by other scripts in the project
    public Recipe GetRecipeById(int id) { return null; }
    public int GetRecipeId(Recipe recipe) { return -1; }
}