/// <summary>
/// Enum for all particle effect types managed by the ParticleManager.
/// Provides type safety and auto-completion instead of magic strings.
/// </summary>
public enum ParticleEffectType 
{ 
    None, // Good practice to have a default/null value 
    Footstep, 
    Interaction, 
    Crafting, 
    Cooking, 
    Eating, 
    LevelUp, 
    Damage, 
    Death 
}