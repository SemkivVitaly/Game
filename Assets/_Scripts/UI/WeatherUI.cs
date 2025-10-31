using UnityEngine;
using UnityEngine.UI;
using TMPro; // 1. Import the TextMeshPro namespace
using System;

// 2. Define a clear data structure for weather information.
// This should ideally be in its own file (e.g., WeatherData.cs).
[Serializable]
public struct WeatherData
{
    public string Description;
    public Sprite Icon;
    public bool IsEffectActive;
}

/*
3. For context, the WeatherManager should expose a static event.
   This allows any class to listen for weather changes without needing a direct reference
   to the WeatherManager instance, promoting loose coupling.

   public class WeatherManager : MonoBehaviour
   {
       public static event Action<WeatherData> OnWeatherChanged;

       // When the weather changes, invoke the event to notify all listeners.
       private void ChangeWeather(WeatherData data)
       {
           OnWeatherChanged?.Invoke(data);
       }
   }
*/

public class WeatherUI : MonoBehaviour
{
    [Header("UI Components")]
    [Tooltip("The TextMeshPro component to display the weather description.")]
    [SerializeField] private TextMeshProUGUI weatherText; // 4. Use TextMeshProUGUI instead of Text

    [Tooltip("The Image component to display the weather icon.")]
    [SerializeField] private Image weatherIcon;

    [Tooltip("The ParticleSystem to play for weather effects like rain or snow.")]
    [SerializeField] private ParticleSystem weatherEffect;

    // 5. Remove the Update() method entirely to avoid polling.
    // 6. Remove FindObjectOfType and the direct reference to WeatherManager.

    private void Awake()
    {
        // 7. Validate dependencies in Awake to fail-fast if not configured correctly.
        if (weatherText == null)
            Debug.LogError($"'{nameof(weatherText)}' is not assigned in the inspector.", this);
        if (weatherIcon == null)
            Debug.LogError($"'{nameof(weatherIcon)}' is not assigned in the inspector.", this);
        if (weatherEffect == null)
            Debug.LogError($"'{nameof(weatherEffect)}' is not assigned in the inspector.", this);
    }

    private void OnEnable()
    {
        // 8. Subscribe to the static event when the UI becomes active.
        WeatherManager.OnWeatherChanged += HandleWeatherChanged;
    }

    private void OnDisable()
    {
        // 9. Always unsubscribe in OnDisable to prevent memory leaks and errors.
        WeatherManager.OnWeatherChanged -= HandleWeatherChanged;
    }

    /// <summary>
    /// This method is now an event handler, called ONLY when the weather changes.
    /// </summary>
    private void HandleWeatherChanged(WeatherData newWeather)
    {
        if (weatherText != null)
        {
            weatherText.text = newWeather.Description;
        }

        if (weatherIcon != null)
        {
            weatherIcon.sprite = newWeather.Icon;
            // Also a good practice to hide the image component if there's no icon.
            weatherIcon.enabled = newWeather.Icon != null;
        }

        if (weatherEffect != null)
        {
            if (newWeather.IsEffectActive && !weatherEffect.isPlaying)
            {
                weatherEffect.Play();
            }
            else if (!newWeather.IsEffectActive && weatherEffect.isPlaying)
            {
                weatherEffect.Stop();
            }
        }
    }
}