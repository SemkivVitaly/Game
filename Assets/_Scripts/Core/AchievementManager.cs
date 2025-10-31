using UnityEngine;
using System.Collections.Generic;
using System.Linq; // Used for convenient initialization.

public class AchievementManager : MonoBehaviour
{
    // Use a static instance for easy access, a common pattern for managers.
    public static AchievementManager Instance { get; private set; }
    
    [Header("Achievement Data")]
    [Tooltip("Assign all AchievementData ScriptableObjects here.")]
    [SerializeField] private List<AchievementData> achievementDataList = new List<AchievementData>();
    
    // The core of the performance improvement: A dictionary for O(1) lookups.
    private Dictionary<int, AchievementStatus> _achievementStatusDict;
    
    // Public event for other systems to subscribe to. This decouples the UI.
    public event System.Action<AchievementStatus> OnAchievementUnlocked;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); // Optional: if this manager should persist across scenes.
        InitializeAchievements();
    }
    
    private void InitializeAchievements()
    {
        _achievementStatusDict = new Dictionary<int, AchievementStatus>();
        foreach (var data in achievementDataList)
        {
            if (data == null)
            {
                Debug.LogWarning("Null AchievementData found in the list.");
                continue;
            }
            if (_achievementStatusDict.ContainsKey(data.achievementID))
            {
                // Error checking for duplicate IDs.
                Debug.LogError($"Duplicate achievement ID detected: {data.achievementID} on '{data.achievementName}'. IDs must be unique.");
                continue;
            }
            _achievementStatusDict[data.achievementID] = new AchievementStatus(data);
        }
    }
    
    /// <summary>
    /// Updates the progress of a specific achievement.
    /// </summary>
    /// <param name="achievementID">The ID of the achievement to update.</param>
    /// <param name="amount">The amount to add to the current progress.</param>
    public void UpdateAchievementProgress(int achievementID, int amount = 1)
    {
        if (_achievementStatusDict.TryGetValue(achievementID, out AchievementStatus status))
        {
            if (status.IsUnlocked) return;
            status.CurrentAmount += amount;
            if (status.CurrentAmount >= status.Data.requiredAmount)
            {
                UnlockAchievement(status);
            }
        }
        else
        {
            Debug.LogWarning($"Attempted to update progress for an unknown achievement ID: {achievementID}");
        }
    }
    
    private void UnlockAchievement(AchievementStatus status)
    {
        if (status.IsUnlocked) return;
        status.IsUnlocked = true;
        // Announce the unlock to any listening systems (like UI, Audio, etc.)
        OnAchievementUnlocked?.Invoke(status);
        Debug.Log($"Achievement unlocked: {status.Data.achievementName}");
    }
    
    #region Utility Methods
    /// <summary>
    /// Gets the runtime status of an achievement by its ID.
    /// </summary>
    /// <returns>The AchievementStatus object or null if not found.</returns>
    public AchievementStatus GetAchievementStatus(int achievementID)
    {
        _achievementStatusDict.TryGetValue(achievementID, out AchievementStatus status);
        return status; // Will be null if the key doesn't exist.
    }
    
    /// <summary>
    /// Checks if a specific achievement is unlocked.
    /// </summary>
    /// <returns>True if unlocked, false otherwise.</returns>
    public bool IsAchievementUnlocked(int achievementID)
    {
        return GetAchievementStatus(achievementID)?.IsUnlocked ?? false;
    }
    
    /// <summary>
    /// Gets the progress of an achievement as a normalized value (0-1).
    /// </summary>
    /// <returns>A float between 0.0 and 1.0 representing progress.</returns>
    public float GetAchievementProgress(int achievementID)
    {
        return GetAchievementStatus(achievementID)?.Progress ?? 0f;
    }
    
    /// <summary>
    /// Returns a read-only collection of all achievement statuses.
    /// Useful for displaying a list of all achievements in the UI.
    /// </summary>
    public IReadOnlyCollection<AchievementStatus> GetAllAchievementStatuses()
    {
        return _achievementStatusDict.Values;
    }
    #endregion
}