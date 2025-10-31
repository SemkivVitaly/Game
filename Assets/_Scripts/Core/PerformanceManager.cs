using UnityEngine;
using UnityEngine.Profiling;
using System.Collections.Generic;
using System;

/// <summary>
/// Manages game performance by monitoring FPS and memory, applying optimizations, 
/// and providing data for other systems. Leverages events for decoupled communication.
/// </summary>
public class PerformanceManager : MonoBehaviour
{
    #region Singleton

    /// <summary>
    /// The static instance of the PerformanceManager.
    /// </summary>
    public static PerformanceManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializePerformanceSettings();
    }

    #endregion

    #region Events

    /// <summary>
    /// Invoked when the FPS and Memory metrics are updated.
    /// Parameters: (currentFPS, currentMemoryMB)
    /// </summary>
    public event Action<float, float> OnPerformanceMetricsUpdated;

    /// <summary>
    /// Invoked when performance drops below a critical threshold.
    /// </summary>
    public event Action OnLowPerformanceDetected;

    #endregion

    [Header("Monitoring Settings")]
    [Tooltip("Enable monitoring and reporting of performance metrics.")]
    public bool enablePerformanceMonitoring = true;
    [Tooltip("The interval in seconds at which to update performance metrics.")]
    public float updateInterval = 1.0f;

    [Header("Performance Targets")]
    [Tooltip("The target frame rate for the application.")]
    public int targetFrameRate = 60;
    [Tooltip("FPS below this percentage of target will trigger a low performance warning.")]
    [Range(0.1f, 1.0f)]
    public float lowFpsThreshold = 0.8f;

    [Header("Quality Settings")]
    [Tooltip("The quality level to apply for Desktop platforms.")]
    public int desktopQualityLevel = 5; // Ultra
    [Tooltip("The quality level to apply for Mobile platforms.")]
    public int mobileQualityLevel = 2; // Medium

    [Header("Optimization Settings")]
    [Tooltip("The maximum number of particles to allow when optimizing for low performance.")]
    public int maxParticlesOnLowPerformance = 500;

    // Public properties for other systems to read
    public float CurrentFPS { get; private set; }
    public float CurrentMemoryMB { get; private set; }

    private float _updateTimer;
    private int _frameCount;
    private readonly List<ParticleSystem> _managedParticleSystems = new List<ParticleSystem>();
    private const float MegabyteConversionFactor = 1024f * 1024f;

    private void InitializePerformanceSettings()
    {
        Application.targetFrameRate = targetFrameRate;

#if UNITY_ANDROID || UNITY_IOS
        QualitySettings.SetQualityLevel(mobileQualityLevel, true);
#else
        QualitySettings.SetQualityLevel(desktopQualityLevel, true);
#endif
    }

    private void Update()
    {
        if (!enablePerformanceMonitoring) return;

        _frameCount++;
        _updateTimer += Time.unscaledDeltaTime;

        if (_updateTimer >= updateInterval)
        {
            CurrentFPS = _frameCount / _updateTimer;
            CurrentMemoryMB = Profiler.GetTotalAllocatedMemoryLong() / MegabyteConversionFactor;

            OnPerformanceMetricsUpdated?.Invoke(CurrentFPS, CurrentMemoryMB);

            if (CurrentFPS < targetFrameRate * lowFpsThreshold)
            {
                OnLowPerformanceDetected?.Invoke();
            }

            // Reset for next interval
            _frameCount = 0;
            _updateTimer -= updateInterval;
        }
    }

    #region Public API

    /// <summary>
    /// Checks if the current performance is considered good based on the target frame rate.
    /// </summary>
    public bool IsPerformanceGood() => CurrentFPS >= targetFrameRate * 0.9f;

    /// <summary>
    /// Applies optimizations to improve performance, such as lowering quality and reducing particle counts.
    /// This can be called by subscribing to the OnLowPerformanceDetected event.
    /// </summary>
    public void OptimizeForLowPerformance()
    {
        Debug.Log("Low performance detected. Applying optimizations.");

        if (QualitySettings.GetQualityLevel() > 0)
        {
            QualitySettings.DecreaseLevel(true);
        }

        foreach (var ps in _managedParticleSystems)
        {
            if (ps == null) continue;
            var main = ps.main;
            main.maxParticles = Mathf.Min(main.maxParticles, maxParticlesOnLowPerformance);
        }
    }

    /// <summary>
    /// Resets optimizations back to the initial platform-default settings.
    /// </summary>
    public void ResetOptimizations()
    {
        Debug.Log("Resetting performance optimizations.");
        InitializePerformanceSettings();
    }

    /// <summary>
    /// Registers a ParticleSystem to be managed and optimized by this manager.
    /// </summary>
    public void RegisterParticleSystem(ParticleSystem ps)
    {
        if (ps != null && !_managedParticleSystems.Contains(ps))
        {
            _managedParticleSystems.Add(ps);
        }
    }

    /// <summary>
    /// Unregisters a ParticleSystem, removing it from performance management.
    /// </summary>
    public void UnregisterParticleSystem(ParticleSystem ps)
    {
        if (ps != null)
        {
            _managedParticleSystems.Remove(ps);
        }
    }

    #endregion
}