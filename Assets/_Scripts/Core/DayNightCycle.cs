using UnityEngine;
using System.Text; // For potential advanced string building

/// <summary>
/// Manages the day-night cycle, controlling the sun's position, color, intensity,
/// and tracking game time.
/// </summary>
public class DayNightCycle : MonoBehaviour
{
    // --- Constants ---
    private const float HOURS_IN_DAY = 24f;
    private const float DEGREES_IN_CIRCLE = 360f;
    private const float SUNRISE_HOUR = 6f;
    private const float SUNSET_HOUR = 18f;
    
    [Header("Time Settings")]
    [Tooltip("The length of a full 24-hour day in real-time seconds.")]
    [Min(1f)]
    [SerializeField] private float dayLengthInSeconds = 600f;
    
    [Tooltip("The time of day to start at (in 24-hour format).")]
    [Range(0f, HOURS_IN_DAY)]
    [SerializeField] private float startTime = 8f;
    
    [Header("Lighting")]
    [Tooltip("The main directional light used as the sun.")]
    [SerializeField] private Light sunLight;
    
    [Tooltip("Controls the sun's intensity over the 24-hour cycle (X-axis: 0-1).")]
    [SerializeField] private AnimationCurve sunIntensityCurve;
    
    [Tooltip("Controls the sun's color over the 24-hour cycle (Time: 0-1).")]
    [SerializeField] private Gradient sunColorGradient;
    
    [Header("Sky")]
    [Tooltip("The material for the skybox. (Feature not yet implemented)")]
    [SerializeField] private Material skyMaterial;
    
    // --- Public Properties ---
    public int CurrentDay { get; private set; }
    public float GameTime { get; private set; } // Current time in hours (0-24)
    public float NormalizedTime => GameTime / HOURS_IN_DAY; // Current time as a 0-1 value
    
    // --- Private State ---
    private float _timeScale;
    
    private void Awake()
    {
        ValidateDependencies();
        InitializeTime();
    }
    
    private void Update()
    {
        UpdateTime();
        UpdateLighting();
    }
    
    private void ValidateDependencies()
    {
        if (sunLight == null)
        {
            Debug.LogError("Sun Light is not assigned in the DayNightCycle. Please assign a Directional Light.", this);
            enabled = false; // Disable component to prevent errors
            return;
        }
        if (sunIntensityCurve == null || sunIntensityCurve.length == 0)
        {
            Debug.LogError("Sun Intensity Curve is not assigned or is empty.", this);
            enabled = false;
            return;
        }
        if (sunColorGradient == null)
        {
            Debug.LogError("Sun Color Gradient is not assigned.", this);
            enabled = false;
            return;
        }
    }
    
    private void InitializeTime()
    {
        CurrentDay = 1;
        GameTime = startTime;
        _timeScale = HOURS_IN_DAY / dayLengthInSeconds;
    }
    
    private void UpdateTime()
    {
        GameTime += Time.deltaTime * _timeScale;
        if (GameTime >= HOURS_IN_DAY)
        {
            GameTime %= HOURS_IN_DAY; // Or GameTime -= HOURS_IN_DAY;
            CurrentDay++;
        }
    }
    
    private void UpdateLighting()
    {
        float normalizedTime = this.NormalizedTime;
        
        // Rotate the sun
        // Offset by -90 degrees so that 0.25 (6 AM) is sunrise (0 degrees) and 0.75 (6 PM) is sunset (180 degrees).
        float sunAngle = normalizedTime * DEGREES_IN_CIRCLE - 90f;
        sunLight.transform.rotation = Quaternion.Euler(sunAngle, 0, 0);
        
        // Update intensity and color
        sunLight.intensity = sunIntensityCurve.Evaluate(normalizedTime);
        sunLight.color = sunColorGradient.Evaluate(normalizedTime);
        
        // TODO: Update sky material properties here if needed.
        // For example: skyMaterial.SetColor("_SkyTint", sunColorGradient.Evaluate(normalizedTime));
        // RenderSettings.skybox = skyMaterial;
    }
    
    #region Public Utility Methods
    /// <summary>
    /// Gets the current game time as a formatted string (HH:mm).
    /// NOTE: Avoid calling this every frame for UI updates to prevent string garbage.
    /// Instead, call it only when the minute changes.
    /// </summary>
    public string GetTimeString()
    {
        int hours = Mathf.FloorToInt(GameTime);
        int minutes = Mathf.FloorToInt((GameTime - hours) * 60);
        return $"{hours:D2}:{minutes:D2}";
    }
    
    /// <summary>
    /// Gets the current day as a formatted string ("Day X").
    /// </summary>
    public string GetDateString()
    {
        return $"Day {CurrentDay}";
    }
    
    /// <summary>
    /// Returns true if the current time is between sunrise and sunset.
    /// </summary>
    public bool IsDayTime()
    {
        return GameTime >= SUNRISE_HOUR && GameTime < SUNSET_HOUR;
    }
    
    /// <summary>
    /// Returns true if the current time is not daytime.
    /// </summary>
    public bool IsNightTime()
    {
        return !IsDayTime();
    }
    #endregion
}