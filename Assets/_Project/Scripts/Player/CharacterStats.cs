using UnityEngine;
using Unity.Netcode;

// Хранит и синхронизирует все характеристики и навыки персонажа.
public class CharacterStats : NetworkBehaviour
{
    // Базовые характеристики
    public NetworkVariable<int> Health = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> MaxHealth = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Hunger = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Thirst = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Hygiene = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Sanity = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    // Дополнительные характеристики
    public NetworkVariable<int> ColdProtection = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> HeatProtection = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Damage = new(10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Agility = new(10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> PeeNeed = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> PoopNeed = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> CriticalChance = new(5, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Luck = new(10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Eloquence = new(10, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    // Навыки
    public NetworkVariable<int> CookingSkill = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> CombatSkill = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> CuttingSkill = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> MixingSkill = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    
    // Очки навыков и уровень
    public NetworkVariable<int> SkillPoints = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Level = new(1, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> Experience = new(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);
    public NetworkVariable<int> ExperienceToNextLevel = new(100, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    [ServerRpc]
    public void TakeDamageServerRpc(int amount)
    {
        Health.Value = Mathf.Max(0, Health.Value - amount);
    }
    
    [ServerRpc]
    public void HealServerRpc(int amount)
    {
        Health.Value = Mathf.Min(MaxHealth.Value, Health.Value + amount);
    }
    
    [ServerRpc]
    public void IncreaseHungerServerRpc(int amount)
    {
        Hunger.Value = Mathf.Min(100, Hunger.Value + amount);
    }
    
    [ServerRpc]
    public void DecreaseHungerServerRpc(int amount)
    {
        Hunger.Value = Mathf.Max(0, Hunger.Value - amount);
    }
    
    [ServerRpc]
    public void IncreaseThirstServerRpc(int amount)
    {
        Thirst.Value = Mathf.Min(100, Thirst.Value + amount);
    }
    
    [ServerRpc]
    public void DecreaseThirstServerRpc(int amount)
    {
        Thirst.Value = Mathf.Max(0, Thirst.Value - amount);
    }
    
    [ServerRpc]
    public void IncreaseHygieneServerRpc(int amount)
    {
        Hygiene.Value = Mathf.Min(100, Hygiene.Value + amount);
    }
    
    [ServerRpc]
    public void DecreaseHygieneServerRpc(int amount)
    {
        Hygiene.Value = Mathf.Max(0, Hygiene.Value - amount);
    }
    
    [ServerRpc]
    public void IncreasePeeNeedServerRpc(int amount)
    {
        PeeNeed.Value = Mathf.Min(100, PeeNeed.Value + amount);
    }
    
    [ServerRpc]
    public void IncreasePoopNeedServerRpc(int amount)
    {
        PoopNeed.Value = Mathf.Min(100, PoopNeed.Value + amount);
    }
    
    [ServerRpc]
    public void AddExperienceServerRpc(int amount)
    {
        Experience.Value += amount;
        
        // Check for level up
        while (Experience.Value >= ExperienceToNextLevel.Value)
        {
            LevelUpServerRpc();
        }
    }
    
    [ServerRpc]
    private void LevelUpServerRpc()
    {
        Level.Value++;
        Experience.Value -= ExperienceToNextLevel.Value;
        ExperienceToNextLevel.Value = (int)(ExperienceToNextLevel.Value * 1.5f);
        SkillPoints.Value += 5; // Give 5 skill points per level
        
        // Increase max health on level up
        MaxHealth.Value += 10;
        Health.Value = MaxHealth.Value; // Fully heal on level up
    }
    
    [ServerRpc]
    public void ImproveSkillServerRpc(SkillType skillType)
    {
        if (SkillPoints.Value <= 0) return;
        
        switch (skillType)
        {
            case SkillType.Cooking:
                CookingSkill.Value++;
                break;
            case SkillType.Combat:
                CombatSkill.Value++;
                break;
            case SkillType.Cutting:
                CuttingSkill.Value++;
                break;
            case SkillType.Mixing:
                MixingSkill.Value++;
                break;
        }
        
        SkillPoints.Value--;
    }

    void Update()
    {
        if(IsServer)
        {
            // На сервере пассивно изменяем статы со временем
            // Увеличиваем нужду со временем
            if (Time.frameCount % 300 == 0) // Примерно каждые 5 секунд
            {
                IncreasePeeNeedServerRpc(1);
                IncreasePoopNeedServerRpc(1);
            }
            
            // Уменьшаем гигиену со временем
            if (Time.frameCount % 600 == 0) // Примерно каждые 10 секунд
            {
                DecreaseHygieneServerRpc(1);
            }
            
            // Уменьшаем голод и жажду со временем
            if (Time.frameCount % 900 == 0) // Примерно каждые 15 секунд
            {
                DecreaseHungerServerRpc(1);
                DecreaseThirstServerRpc(1);
            }
        }
    }
}

public enum SkillType
{
    Cooking,
    Combat,
    Cutting,
    Mixing
}