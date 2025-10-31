using UnityEngine;

[CreateAssetMenu(fileName = "New Achievement", menuName = "Achievements/Achievement Data")]
public class AchievementData : ScriptableObject
{
    [Tooltip("Unique ID for this achievement. Must not be shared by any other achievement.")]
    public int achievementID;
    
    [Tooltip("The public name of the achievement.")]
    public string achievementName;
    
    [Tooltip("The description of what the user needs to do.")]
    [TextArea]
    public string achievementDescription;
    
    [Tooltip("Is this achievement hidden until it is unlocked?")]
    public bool isSecret = false;
    
    [Tooltip("The value that must be reached to unlock this achievement.")]
    public int requiredAmount = 1;
}