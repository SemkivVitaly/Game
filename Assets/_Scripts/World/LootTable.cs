using UnityEngine;
using System.Collections.Generic;
using BumStorane.Items;

[CreateAssetMenu(fileName = "New Loot Table", menuName = "Game/Loot Table")]
public class LootTable : ScriptableObject
{
    [System.Serializable]
    public class LootEntry
    {
        public ItemSO item;
        [Range(0, 100)] public float weight = 10;
        [Range(1, 10)] public int minQuantity = 1;
        [Range(1, 10)] public int maxQuantity = 1;
        [Range(0, 100)] public float minDurability = 100;
        [Range(0, 100)] public float maxDurability = 100;
        [Range(0, 100)] public float minCleanliness = 100;
        [Range(0, 100)] public float maxCleanliness = 100;
        [Range(0, 100)] public float minFreshness = 100;
        [Range(0, 100)] public float maxFreshness = 100;
    }
    
    public List<LootEntry> lootEntries = new List<LootEntry>();
    
    public ItemState GenerateLoot(ItemDatabase itemDatabase)
    {
        if (lootEntries.Count == 0) return new ItemState { ItemID = -1 };
        
        // Calculate total weight
        float totalWeight = 0;
        foreach (var entry in lootEntries)
        {
            totalWeight += entry.weight;
        }
        
        // Select random entry based on weight
        float randomValue = Random.Range(0, totalWeight);
        float currentWeight = 0;
        
        foreach (var entry in lootEntries)
        {
            currentWeight += entry.weight;
            if (randomValue <= currentWeight)
            {
                // Generate item state
                int itemID = itemDatabase.GetItemID(entry.item);
                if (itemID == -1) return new ItemState { ItemID = -1 };
                
                return new ItemState
                {
                    ItemID = itemID,
                    StackSize = Random.Range(entry.minQuantity, entry.maxQuantity + 1),
                    Durability = Random.Range(entry.minDurability, entry.maxDurability),
                    Cleanliness = Random.Range(entry.minCleanliness, entry.maxCleanliness),
                    Freshness = Random.Range(entry.minFreshness, entry.maxFreshness)
                };
            }
        }
        
        // Fallback
        return new ItemState { ItemID = -1 };
    }
}
