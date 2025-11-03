using UnityEngine;

[CreateAssetMenu(fileName = "New Food", menuName = "Inventory/Food")]
public class FoodData : ItemData
{
    public float freshnessDecayRate;
    public int healthRestore;
    public int hungerRestore;
    public int thirstRestore;
}