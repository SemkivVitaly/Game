using UnityEngine;
using UnityEngine.UI;
using TMPro; // Use TextMeshPro
using System.Collections.Generic;
using System.Collections; // For IEnumerator

// It's good practice to wrap systems in a namespace
namespace YourGame.UI 
{
    public class NotificationSystem : MonoBehaviour 
    {
        #region Singleton Pattern
        // A simpler, more robust Awake-based singleton pattern.
        public static NotificationSystem Instance { get; private set; }
        
        private void Awake() 
        {
            if (Instance == null) 
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                // Validate required components on startup for fail-fast debugging.
                ValidateComponents();
            }
            else 
            {
                Destroy(gameObject);
            }
        }
        #endregion

        // Using a struct avoids heap allocation for each notification, reducing GC pressure.
        // It's private to encapsulate the system's internal data structure.
        private readonly struct Notification 
        {
            public readonly string Title;
            public readonly string Message;
            public readonly float Duration;
            public readonly NotificationType Type;
            
            public Notification(string title, string message, float duration, NotificationType type) 
            {
                Title = title;
                Message = message;
                Duration = duration;
                Type = type;
            }
        }

        public enum NotificationType 
        {
            Info,
            Success,
            Warning,
            Error
        }

        // A serializable struct to easily configure colors in the Inspector.
        // This is more maintainable than a hard-coded switch statement.
        [System.Serializable]
        private struct NotificationStyle 
        {
            public NotificationType Type;
            public Color BackgroundColor;
            public Sprite Icon; // Added icon support
        }

        [Header("UI Components")]
        [SerializeField] private GameObject notificationPanel;
        [SerializeField] private TextMeshProUGUI notificationTitleText; // Switched to TextMeshPro
        [SerializeField] private TextMeshProUGUI notificationMessageText;
        [SerializeField] private Image notificationIcon;
        [SerializeField] private Image notificationBackground;

        [Header("Visual Settings")]
        [SerializeField] private float defaultDuration = 3f;
        [SerializeField] private List<NotificationStyle> notificationStyles;

        // A dictionary provides fast lookups for styles based on type.
        private Dictionary<NotificationType, NotificationStyle> _styleMap;
        private readonly Queue<Notification> _notificationQueue = new Queue<Notification>();
        private Coroutine _notificationCoroutine;

        private void Start() 
        {
            // Initialize the style map from the Inspector list for O(1) lookups.
            _styleMap = new Dictionary<NotificationType, NotificationStyle>();
            foreach (var style in notificationStyles) 
            {
                if (!_styleMap.ContainsKey(style.Type)) 
                {
                    _styleMap.Add(style.Type, style);
                }
            }
            notificationPanel.SetActive(false);
        }

        private void ValidateComponents() 
        {
            // Assertions help catch setup errors immediately in the editor.
            Debug.Assert(notificationPanel != null, "Notification Panel is not assigned.", this);
            Debug.Assert(notificationTitleText != null, "Notification Title Text is not assigned.", this);
            Debug.Assert(notificationMessageText != null, "Notification Message Text is not assigned.", this);
            Debug.Assert(notificationIcon != null, "Notification Icon is not assigned.", this);
            Debug.Assert(notificationBackground != null, "Notification Background is not assigned.", this);
        }

        public void ShowNotification(string title, string message, NotificationType type = NotificationType.Info, float? duration = null) 
        {
            var notification = new Notification(
                title,
                message,
                duration ?? defaultDuration, // Use default duration if none is provided
                type
            );
            
            _notificationQueue.Enqueue(notification);
            
            // If a notification isn't already running, start the coroutine.
            if (_notificationCoroutine == null) 
            {
                _notificationCoroutine = StartCoroutine(ProcessNotificationQueue());
            }
        }

        // A coroutine is far more efficient than polling in Update().
        // It consumes no resources while waiting.
        private IEnumerator ProcessNotificationQueue() 
        {
            while (_notificationQueue.Count > 0) 
            {
                var currentNotification = _notificationQueue.Dequeue();
                
                // Update UI content
                notificationTitleText.text = currentNotification.Title;
                notificationMessageText.text = currentNotification.Message;
                
                // Apply style from our dictionary
                if (_styleMap.TryGetValue(currentNotification.Type, out var style)) 
                {
                    notificationBackground.color = style.BackgroundColor;
                    notificationIcon.sprite = style.Icon;
                    notificationIcon.enabled = style.Icon != null;
                }
                
                // Show panel and wait for the specified duration
                notificationPanel.SetActive(true);
                yield return new WaitForSeconds(currentNotification.Duration);
                notificationPanel.SetActive(false);
                
                // Add a small delay between notifications for better UX
                yield return new WaitForSeconds(0.2f);
            }
            
            // Queue is empty, so we can stop the coroutine.
            _notificationCoroutine = null;
        }

        #region Convenience Methods
        public void ShowInfo(string title, string message) => ShowNotification(title, message, NotificationType.Info);
        public void ShowSuccess(string title, string message) => ShowNotification(title, message, NotificationType.Success);
        public void ShowWarning(string title, string message) => ShowNotification(title, message, NotificationType.Warning);
        public void ShowError(string title, string message) => ShowNotification(title, message, NotificationType.Error);

        // Example game-specific methods with correct string interpolation
        public void ShowAchievementUnlocked(string achievementName) 
        {
            ShowNotification("Achievement Unlocked", achievementName, NotificationType.Success);
        }

        public void ShowQuestCompleted(string questName) 
        {
            ShowNotification("Quest Completed", questName, NotificationType.Success);
        }

        public void ShowLevelUp(string skillName, int newLevel) 
        {
            // Corrected C# string interpolation syntax
            ShowNotification("Level Up", $"{skillName} reached level {newLevel}!", NotificationType.Success);
        }

        public void ShowItemCrafted(string itemName) 
        {
            ShowNotification("Item Crafted", $"You crafted {itemName}!", NotificationType.Info);
        }
        #endregion
    }
}