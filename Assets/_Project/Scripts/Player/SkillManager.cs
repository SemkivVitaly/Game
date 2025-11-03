using UnityEngine;
using Unity.Netcode;

// Управляет навыками персонажа и разблокированными способностями
public class SkillManager : NetworkBehaviour
{
    [SerializeField] private CharacterStats characterStats;
    
    // Разблокированные способности
    public NetworkVariable<bool> CanHoldTraysInBothHands = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> PassiveSkillGain = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> PassiveStatGain = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<bool> UnlockNewRecipes = new(false, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    // Бонусы от навыков
    public NetworkVariable<float> CookingSpeedBonus = new(1.0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<float> CombatDamageBonus = new(1.0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<float> CuttingSpeedBonus = new(1.0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<float> MixingSpeedBonus = new(1.0f, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    private void Start()
    {
        if (characterStats == null)
        {
            characterStats = GetComponent<CharacterStats>();
        }
    }
    
    void Update()
    {
        if (IsServer)
        {
            UpdateSkillBonuses();
            CheckForAbilityUnlocks();
        }
    }
    
    private void UpdateSkillBonuses()
    {
        if (characterStats == null) return;
        
        // Update cooking speed bonus based on cooking skill
        float cookingBonus = 1.0f + (characterStats.CookingSkill.Value * 0.05f);
        if (Mathf.Abs(CookingSpeedBonus.Value - cookingBonus) > 0.01f)
        {
            CookingSpeedBonus.Value = cookingBonus;
        }
        
        // Update combat damage bonus based on combat skill
        float combatBonus = 1.0f + (characterStats.CombatSkill.Value * 0.03f);
        if (Mathf.Abs(CombatDamageBonus.Value - combatBonus) > 0.01f)
        {
            CombatDamageBonus.Value = combatBonus;
        }
        
        // Update cutting speed bonus based on cutting skill
        float cuttingBonus = 1.0f + (characterStats.CuttingSkill.Value * 0.04f);
        if (Mathf.Abs(CuttingSpeedBonus.Value - cuttingBonus) > 0.01f)
        {
            CuttingSpeedBonus.Value = cuttingBonus;
        }
        
        // Update mixing speed bonus based on mixing skill
        float mixingBonus = 1.0f + (characterStats.MixingSkill.Value * 0.04f);
        if (Mathf.Abs(MixingSpeedBonus.Value - mixingBonus) > 0.01f)
        {
            MixingSpeedBonus.Value = mixingBonus;
        }
    }
    
    private void CheckForAbilityUnlocks()
    {
        if (characterStats == null) return;
        
        // Unlock abilities based on skill levels
        if (characterStats.CookingSkill.Value >= 5 && !UnlockNewRecipes.Value)
        {
            UnlockNewRecipes.Value = true;
        }
        
        if (characterStats.CombatSkill.Value >= 3 && !PassiveSkillGain.Value)
        {
            PassiveSkillGain.Value = true;
        }
        
        if (characterStats.CuttingSkill.Value >= 4 && !CanHoldTraysInBothHands.Value)
        {
            CanHoldTraysInBothHands.Value = true;
        }
        
        if (characterStats.MixingSkill.Value >= 3 && !PassiveStatGain.Value)
        {
            PassiveStatGain.Value = true;
        }
    }
    
    [ServerRpc]
    public void UnlockAbilityServerRpc(AbilityType abilityType)
    {
        switch (abilityType)
        {
            case AbilityType.HoldTraysInBothHands:
                CanHoldTraysInBothHands.Value = true;
                break;
            case AbilityType.PassiveSkillGain:
                PassiveSkillGain.Value = true;
                break;
            case AbilityType.PassiveStatGain:
                PassiveStatGain.Value = true;
                break;
            case AbilityType.UnlockNewRecipes:
                UnlockNewRecipes.Value = true;
                break;
        }
    }
    
    // Methods to get bonuses for specific actions
    public float GetCookingSpeedMultiplier()
    {
        return CookingSpeedBonus.Value;
    }
    
    public float GetCombatDamageMultiplier()
    {
        return CombatDamageBonus.Value;
    }
    
    public float GetCuttingSpeedMultiplier()
    {
        return CuttingSpeedBonus.Value;
    }
    
    public float GetMixingSpeedMultiplier()
    {
        return MixingSpeedBonus.Value;
    }
    
    // Check if abilities are unlocked
    public bool CanHoldTraysInBothHandsAbility()
    {
        return CanHoldTraysInBothHands.Value;
    }
    
    public bool HasPassiveSkillGain()
    {
        return PassiveSkillGain.Value;
    }
    
    public bool HasPassiveStatGain()
    {
        return PassiveStatGain.Value;
    }
    
    public bool CanUnlockNewRecipes()
    {
        return UnlockNewRecipes.Value;
    }
}

public enum AbilityType
{
    HoldTraysInBothHands,
    PassiveSkillGain,
    PassiveStatGain,
    UnlockNewRecipes
}