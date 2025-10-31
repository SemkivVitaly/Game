using UnityEngine;

[System.Serializable]
public class AchievementStatus
{
    // A reference to the static data of the achievement.
    public AchievementData Data { get; private set; }
    public int CurrentAmount { get; set; }
    public bool IsUnlocked { get; set; }
    
    public float Progress => (Data.requiredAmount > 0) ? Mathf.Clamp01((float)CurrentAmount / Data.requiredAmount) : 0f;
    
    public AchievementStatus(AchievementData data)
    {
        Data = data;
        CurrentAmount = 0;
        IsUnlocked = false;
    }
}