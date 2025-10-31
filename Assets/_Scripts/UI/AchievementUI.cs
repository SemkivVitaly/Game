using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro; // Use TextMeshPro
using UnityEngine.Assertions; // For validation

public class AchievementUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject achievementPanel;
    [SerializeField] private Transform achievementListContainer;
    [SerializeField] private Button closeButton;
    
    [Header("Prefabs")]
    [SerializeField] private AchievementItemUI achievementItemPrefab;
    
    [Header("References")]
    [SerializeField] private AchievementManager achievementManager;
    
    // This list now serves as our object pool.
    private readonly List<AchievementItemUI> _achievementItemPool = new List<AchievementItemUI>();
    
    private void Awake()
    {
        // Fail-fast validation. Ensures all required references are set in the inspector.
        Assert.IsNotNull(achievementPanel, $"Achievement Panel is not assigned on {gameObject.name}");
        Assert.IsNotNull(achievementListContainer, $"Achievement List Container is not assigned on {gameObject.name}");
        Assert.IsNotNull(closeButton, $"Close Button is not assigned on {gameObject.name}");
        Assert.IsNotNull(achievementItemPrefab, $"Achievement Item Prefab is not assigned on {gameObject.name}");
        Assert.IsNotNull(achievementManager, $"Achievement Manager is not assigned on {gameObject.name}");
    }
    
    private void Start()
    {
        achievementPanel.SetActive(false);
        closeButton.onClick.AddListener(HideAchievementUI);
        
        // It's often safer to subscribe/unsubscribe in OnEnable/OnDisable
        // if this object can be toggled, but Start/OnDestroy is fine for persistent UI.
        GameEventManager.onAchievementUnlocked += OnAchievementUnlocked;
    }
    
    private void OnDestroy()
    {
        // Always unsubscribe to prevent memory leaks and null reference errors
        if (closeButton != null)
        {
            closeButton.onClick.RemoveListener(HideAchievementUI);
        }
        GameEventManager.onAchievementUnlocked -= OnAchievementUnlocked;
    }
    
    public void ShowAchievementUI()
    {
        achievementPanel.SetActive(true);
        RefreshAchievementList();
    }
    
    public void HideAchievementUI()
    {
        achievementPanel.SetActive(false);
    }
    
    /// <summary>
    /// Refreshes the achievement list using an object pool to avoid expensive
    /// Instantiate/Destroy calls, preventing CPU spikes and garbage collection.
    /// </summary>
    private void RefreshAchievementList()
    {
        var allAchievements = achievementManager.achievements;
        
        // Loop through all achievements and update the UI pool accordingly.
        for (int i = 0; i < allAchievements.Count; i++)
        {
            AchievementItemUI itemUI;
            if (i < _achievementItemPool.Count)
            {
                // Reuse an existing UI item from the pool.
                itemUI = _achievementItemPool[i];
            }
            else
            {
                // Not enough items in the pool, so instantiate a new one.
                itemUI = Instantiate(achievementItemPrefab, achievementListContainer);
                _achievementItemPool.Add(itemUI);
            }
            
            itemUI.Setup(allAchievements[i]);
            itemUI.gameObject.SetActive(true); // Ensure the reused item is visible.
        }
        
        // If the pool has more items than there are achievements,
        // deactivate the extra ones.
        for (int i = allAchievements.Count; i < _achievementItemPool.Count; i++)
        {
            _achievementItemPool[i].gameObject.SetActive(false);
        }
    }
    
    private void OnAchievementUnlocked(AchievementStatus achievement)
    {
        // Using null-conditional operator for safety if the instance is destroyed.
        NotificationSystem.Instance?.ShowNotification(
            "Achievement Unlocked!",
            achievement.Data.achievementName,
            NotificationSystem.NotificationType.Success,
            3f
        );
        
        // Update the UI only if it's currently visible.
        if (achievementPanel.activeSelf)
        {
            RefreshAchievementList();
        }
    }
}

// UI component for individual achievement items
public class AchievementItemUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TMP_Text achievementNameText;
    [SerializeField] private TMP_Text achievementDescriptionText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Image achievementIcon;
    [SerializeField] private Image background;
    
    [Header("Configuration")]
    [SerializeField] private Color lockedColor = Color.gray;
    [SerializeField] private Color unlockedColor = Color.yellow;
    [SerializeField] private string unlockedStatusText = "UNLOCKED";
    
    /// <summary>
    /// Configures the UI element with data from an AchievementStatus object.
    /// </summary>
    /// <param name="achievementData">The achievement data to display.</param>
    public void Setup(AchievementStatus achievementData)
    {
        if (achievementData == null)
        {
            Debug.LogError("Setup called with null achievement data.", this);
            gameObject.SetActive(false); // Hide this item if data is invalid.
            return;
        }
        
        // Using null-conditional operators for safety, though Awake validation in the controller is primary.
        achievementNameText?.SetText(achievementData.Data.achievementName);
        achievementDescriptionText?.SetText(achievementData.Data.achievementDescription);
        
        if (progressText != null)
        {
            if (achievementData.IsUnlocked)
            {
                progressText.SetText(unlockedStatusText);
            }
            else
            {
                // Fixed the string interpolation bug and using SetText for performance.
                progressText.SetText($"{achievementData.CurrentAmount}/{achievementData.Data.requiredAmount}");
            }
        }
        
        // The original code assumed an 'icon' property. Uncomment and adapt if your Achievement class has one.
        // if (achievementIcon != null && achievementData.icon != null)
        // {
        //     achievementIcon.sprite = achievementData.icon;
        //     achievementIcon.enabled = true;
        // }
        // else if (achievementIcon != null)
        // {
        //     achievementIcon.enabled = false;
        // }
        
        if (background != null)
        {
            background.color = achievementData.IsUnlocked ? unlockedColor : lockedColor;
        }
    }
}