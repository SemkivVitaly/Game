using UnityEngine;
using UnityEngine.UI;
using TMPro; // Import the TextMeshPro namespace

// It's good practice to place UI scripts in a specific namespace.
namespace YourGame.UI
{
    /// <summary>
    /// Manages the display of game time, date, and a time-of-day progress bar.
    /// This component requires references to be set in the Inspector.
    /// </summary>
    [AddComponentMenu("UI/Time UI")]
    public sealed class TimeUI : MonoBehaviour
    {
        [Header("UI Components")]
        [SerializeField, Tooltip("The TextMeshPro component to display the current time.")]
        private TextMeshProUGUI _timeText;

        [SerializeField, Tooltip("The TextMeshPro component to display the current date.")]
        private TextMeshProUGUI _dateText;

        [SerializeField, Tooltip("The Image component used as a progress bar for the time of day.")]
        private Image _timeProgressImage;

        [Header("Dependencies")]
        [SerializeField, Tooltip("The DayNightCycle system that provides the time and date data.")]
        private DayNightCycle _dayNightCycle;

        private void Awake()
        {
            // Validate all required references in Awake.
            // If any are missing, log an error and disable the component
            // to prevent null reference exceptions and unnecessary Update calls.
            if (_timeText == null || _dateText == null || _timeProgressImage == null || _dayNightCycle == null)
            {
                Debug.LogError($"[{nameof(TimeUI)}] Missing required component references. Please assign them in the Inspector. Disabling component.", this);
                enabled = false;
                return;
            }
        }

        private void Update()
        {
            // By validating in Awake, we can safely access references here without null checks.
            
            // Update time and date displays.
            // Note: GetTimeString() and GetDateString() may cause garbage allocation.
            // For high-performance needs, consider an optimized string formatting approach.
            _timeText.text = _dayNightCycle.GetTimeString();
            _dateText.text = _dayNightCycle.GetDateString();

            // Update the time progress bar.
            // It's better for DayNightCycle to provide a normalized value (0-1) directly.
            // This avoids magic numbers (like 24f) and keeps the logic within the relevant system.
            // Assuming DayNightCycle has a 'NormalizedTimeOfDay' property.
            _timeProgressImage.fillAmount = _dayNightCycle.NormalizedTimeOfDay;
        }
    }

    /*
    // NOTE: The DayNightCycle class should be modified to include a normalized property like this:
    public class DayNightCycle : MonoBehaviour
    {
        public float GameTime { get; private set; }
        public const float HoursInDay = 24f;

        // This property provides a normalized value, encapsulating the logic.
        public float NormalizedTimeOfDay => GameTime / HoursInDay;

        public string GetTimeString() { 
            // ... implementation ... 
        }
        public string GetDateString() { 
            // ... implementation ... 
        }
        // ... other class logic ...
    }
    */
}