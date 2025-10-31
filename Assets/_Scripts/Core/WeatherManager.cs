using UnityEngine;
using System; // Required for System.Action

/// <summary>
/// Manages the game's weather system, cycling through different weather types
/// at a set interval and applying visual and gameplay effects.
/// </summary>
public enum WeatherType 
{ 
    Sunny, 
    Cloudy, 
    Rainy, 
    Stormy, 
    Snowy 
}

public class WeatherManager : MonoBehaviour
{
    [Header("Weather Settings")]
    [Tooltip("The interval in seconds between weather changes.")]
    [SerializeField] private float weatherChangeInterval = 300f; // 5 minutes
    [Tooltip("The initial weather type when the game starts.")]
    [SerializeField] private WeatherType startingWeather = WeatherType.Sunny;
    
    [Header("Weather Effects (Visual)")]
    [SerializeField] private ParticleSystem rainEffect;
    [SerializeField] private ParticleSystem snowEffect;
    [SerializeField] private Light lightningLight;
    
    [Header("Weather Impact (Gameplay)")]
    [Tooltip("Movement speed multiplier during snowy weather.")]
    [SerializeField] private float snowMovementSpeedMultiplier = 0.8f;
    [Tooltip("How much faster hygiene decays in rain or storms.")]
    [SerializeField] private float rainHygieneDecayMultiplier = 1.5f;
    
    // Public event that other systems can subscribe to.
    public static event Action<WeatherType> OnWeatherChanged;
    
    // Public property to get the current weather, with a private setter for encapsulation.
    public WeatherType CurrentWeather { get; private set; }
    
    // Private fields
    private float weatherTimer;
    private static WeatherType[] weatherTypes; // Cached array to prevent GC allocation
    
    private void Awake()
    {
        // Cache the enum values once at the start to avoid runtime allocation and reflection.
        if (weatherTypes == null)
        {
            weatherTypes = (WeatherType[])Enum.GetValues(typeof(WeatherType));
        }
    }
    
    private void Start()
    {
        // Proactively check for missing references to help with debugging.
        ValidateReferences();
        
        // Set initial state
        weatherTimer = weatherChangeInterval;
        ChangeWeather(startingWeather, true); // Force set initial weather
    }
    
    private void Update()
    {
        weatherTimer -= Time.deltaTime;
        if (weatherTimer <= 0f)
        {
            ChangeToRandomWeather();
            weatherTimer = weatherChangeInterval;
        }
    }
    
    /// <summary>
    /// Changes the weather to a new random type, ensuring it's different from the current one.
    /// </summary>
    private void ChangeToRandomWeather()
    {
        WeatherType newWeather;
        // Use a do-while loop to guarantee the new weather is different.
        do
        {
            newWeather = weatherTypes[UnityEngine.Random.Range(0, weatherTypes.Length)];
        } while (newWeather == CurrentWeather && weatherTypes.Length > 1);
        
        ChangeWeather(newWeather);
    }
    
    /// <summary>
    /// Sets the weather to a specific type and updates all effects.
    /// </summary>
    /// <param name="newWeather">The WeatherType to change to.</param>
    /// <param name="isInitialSet">If true, suppresses the debug log for the initial setup.</param>
    private void ChangeWeather(WeatherType newWeather, bool isInitialSet = false)
    {
        if (CurrentWeather == newWeather && !isInitialSet) return;
        
        CurrentWeather = newWeather;
        
        if (!isInitialSet)
        {
            Debug.Log($"Weather changed to {CurrentWeather}");
        }
        
        UpdateWeatherVisuals();
        
        // Fire the event to notify other systems of the change.
        OnWeatherChanged?.Invoke(CurrentWeather);
    }
    
    /// <summary>
    /// Updates the visual effects based on the current weather.
    /// </summary>
    private void UpdateWeatherVisuals()
    {
        // A single method call to enable/disable is cleaner.
        SetEffectActive(rainEffect, CurrentWeather == WeatherType.Rainy || CurrentWeather == WeatherType.Stormy);
        SetEffectActive(snowEffect, CurrentWeather == WeatherType.Snowy);
        
        if (lightningLight != null)
        {
            lightningLight.enabled = (CurrentWeather == WeatherType.Stormy);
            // In a real implementation, you would add a lightning flash coroutine here.
        }
    }
    
    /// <summary>
    /// Helper method to safely play or stop a particle system.
    /// </summary>
    private void SetEffectActive(ParticleSystem effect, bool active)
    {
        if (effect == null) return;
        
        if (active && !effect.isPlaying)
        {
            effect.Play();
        }
        else if (!active && effect.isPlaying)
        {
            effect.Stop();
        }
    }
    
    // These getter methods are now simplified and use the serialized fields.
    public float GetHygieneDecayMultiplier()
    {
        switch (CurrentWeather)
        {
            case WeatherType.Rainy:
            case WeatherType.Stormy:
                return rainHygieneDecayMultiplier;
            default:
                return 1.0f;
        }
    }
    
    public float GetMovementSpeedMultiplier()
    {
        return CurrentWeather == WeatherType.Snowy ? snowMovementSpeedMultiplier : 1.0f;
    }
    
    private void ValidateReferences()
    {
        if (rainEffect == null) Debug.LogWarning("WeatherManager: Rain Effect Particle System is not assigned.", this);
        if (snowEffect == null) Debug.LogWarning("WeatherManager: Snow Effect Particle System is not assigned.", this);
        if (lightningLight == null) Debug.LogWarning("WeatherManager: Lightning Light is not assigned.", this);
    }
}