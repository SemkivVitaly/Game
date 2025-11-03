using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Loot Table", menuName = "World/Loot Table")]
public class LootTable : ScriptableObject
{
    [System.Serializable]
    public class LootDrop
    {
        public ItemData item;
        [Range(0f, 1f)]
        public float dropChance;
    }

    public List<LootDrop> drops;

    public ItemData GetRandomItem()
    {
        float randomValue = Random.value;
        foreach (var drop in drops)
        {
            if (randomValue <= drop.dropChance)
            {
                return drop.item;
            }
        }
        return null;
    }
}