using UnityEngine;
using BumStorane.Items;
using BumStorane.Player;

/// <summary>
/// Abstract base class for consumable items.
/// Contains all shared logic and properties for consumable items.
/// </summary>
public abstract class ConsumableSO : ItemSO, IConsumable 
{ 
    [Header("Consumable Properties")] 
    [Tooltip("How much hunger it satisfies.")] 
    [SerializeField] private float nutritionValue = 0f; 
    [Tooltip("How much thirst it satisfies.")] 
    [SerializeField] private float hydrationValue = 0f; 
    [Tooltip("How much energy it restores.")] 
    [SerializeField] private float energyValue = 0f; 
    
    [Header("Status Effects")] 
    [Tooltip("Health restored when consumed.")] 
    [SerializeField] private float healthRestore = 0f; 
    [Tooltip("Chance of getting sick (0-100%).")] 
    [Range(0f, 100f)] 
    [SerializeField] private float sicknessChance = 0f; 

    /// <summary> 
    /// The virtual Consume method applies all common effects. 
    /// It can be overridden by derived classes for unique behaviors. 
    /// </summary> 
    public virtual void Consume(CharacterStats characterStats) 
    { 
        if (characterStats == null) return; 
        
        // Apply base stat effects 
        characterStats.Eat(nutritionValue); 
        characterStats.Drink(hydrationValue); 
        characterStats.Sleep(energyValue); 
        
        if (healthRestore > 0) 
        { 
            characterStats.Heal(Mathf.RoundToInt(healthRestore)); 
        } 
        
        // Chance of getting sick 
        if (sicknessChance > 0 && Random.Range(0f, 100f) < sicknessChance) 
        { 
            // TODO: Apply a more robust sickness effect via an event or direct call 
            Debug.Log($"Became sick from consuming {itemName}!"); 
        } 
        
        Debug.Log($"Consumed {itemName}. Nutrition: +{nutritionValue}, Hydration: +{hydrationValue}."); 
    } 
}