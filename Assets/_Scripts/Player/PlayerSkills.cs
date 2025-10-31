using UnityEngine;
using Unity.Netcode;
using System;

public enum SkillType 
{ 
    Cooking,    // Оригинальный навык
    Crafting,   // Оригинальный навык
    Survival,   // Оригинальный навык
    Cutting,    // Резка продуктов
    Combat,     // Бой
    Mixing      // Перемешивание
}

[System.Serializable]
public struct SkillData : INetworkSerializable, IEquatable<SkillData> 
{
    public int Level;
    public int Experience;
    
    public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter 
    {
        serializer.SerializeValue(ref Level);
        serializer.SerializeValue(ref Experience);
    }
    
    public bool Equals(SkillData other) 
    {
        return Level == other.Level && Experience == other.Experience;
    }
}

public class PlayerSkills : NetworkBehaviour 
{
    [Header("Skill Settings")]
    private const int ExperienceCurveMultiplier = 100;
    
    public readonly NetworkList<SkillData> Skills = new NetworkList<SkillData>();
    
    #region Server-side Logic
    public override void OnNetworkSpawn() 
    {
        if (IsServer) 
        {
            InitializeSkills();
        }
    }
    
    private void InitializeSkills() 
    {
        if (Skills.Count > 0) return;

        foreach (SkillType skillType in Enum.GetValues(typeof(SkillType))) 
        {
            Skills.Add(new SkillData { Level = 1, Experience = 0 });
        }
    }
    
    [ServerRpc]
    public void AddExperienceServerRpc(SkillType skillType, int amount) 
    {
        if (amount <= 0) return;
        
        int skillIndex = (int)skillType;
        if (skillIndex < 0 || skillIndex >= Skills.Count) return;
        
        SkillData currentSkill = Skills[skillIndex];
        currentSkill.Experience += amount;
        int requiredExp = GetExperienceForNextLevel(currentSkill.Level);
        
        while (currentSkill.Experience >= requiredExp) 
        {
            currentSkill.Level++;
            currentSkill.Experience -= requiredExp;
            Debug.Log($"{skillType} skill leveled up! New level: {currentSkill.Level}");
            requiredExp = GetExperienceForNextLevel(currentSkill.Level);
        }
        
        Skills[skillIndex] = currentSkill;
    }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    [ServerRpc]
    public void SetSkillLevelServerRpc(SkillType skillType, int level)
    {
        int skillIndex = (int)skillType;
        if (skillIndex < 0 || skillIndex >= Skills.Count || level < 1) return;

        SkillData currentSkill = Skills[skillIndex];
        currentSkill.Level = level;
        currentSkill.Experience = 0;
        Skills[skillIndex] = currentSkill;
    }
#endif
    #endregion
    
    #region Client-side Accessors
    public int GetSkillLevel(SkillType skillType) 
    {
        int index = (int)skillType;
        if (index < 0 || index >= Skills.Count) return 0;
        return Skills[index].Level;
    }
    
    public int GetSkillExperience(SkillType skillType) 
    {
        int index = (int)skillType;
        if (index < 0 || index >= Skills.Count) return 0;
        return Skills[index].Experience;
    }
    
    public static int GetExperienceForNextLevel(int currentLevel) 
    {
        return currentLevel * currentLevel * ExperienceCurveMultiplier;
    }

    // Пример использования
    public void UsePrimarySkill()
    {
        if (!IsOwner) return;
        // Эта логика должна быть на клиенте и вызывать RPC
        Debug.Log("Using primary combat skill!");
        AddExperienceServerRpc(SkillType.Combat, 10);
    }
    #endregion
}
