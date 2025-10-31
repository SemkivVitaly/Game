using BumStorane.Player;

/// <summary>
/// Interface for any item that can be consumed.
/// Defines the contract for applying consumable effects to character stats.
/// </summary>
public interface IConsumable 
{ 
    /// <summary> 
    /// Applies the consumable's effects to the target character's stats. 
    /// </summary> 
    /// <param name="characterStats">The stats of the character consuming the item.</param> 
    void Consume(CharacterStats characterStats); 
}