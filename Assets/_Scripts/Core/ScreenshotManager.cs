using UnityEngine;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System;

/// <summary>
/// Manages taking and saving screenshots with various options for resolution and camera targeting.
/// Optimized for performance by using asynchronous file I/O and caching RenderTextures.
/// </summary>
public class ScreenshotManager : MonoBehaviour
{
    #region Public Events
    /// <summary>
    /// Invoked when a screenshot has been successfully saved. Passes the full file path.
    /// </summary>
    public static event Action<string> OnScreenshotSaved;
    #endregion

    #region Inspector Settings
    [Header("Activation Settings")]
    [Tooltip("If true, screenshots can be taken.")]
    [SerializeField] private bool enableScreenshots = true;
    [Tooltip("The key to press to take a standard screenshot.")]
    [SerializeField] private KeyCode screenshotKey = KeyCode.F12;
    
    [Header("File Settings")]
    [Tooltip("The subdirectory within Application.persistentDataPath to save screenshots.")]
    [SerializeField] private string screenshotDirectory = "Screenshots";
    [Tooltip("The prefix for the generated screenshot filename.")]
    [SerializeField] private string filenamePrefix = "Screenshot";
    [Tooltip("If true, a timestamp will be appended to the filename.")]
    [SerializeField] private bool includeTimestamp = true;
    #endregion

    #region Private Fields
    private string _fullDirectoryPath;
    // Cached objects to prevent GC allocation during capture
    private Texture2D _cachedTexture;
    private RenderTexture _cachedRenderTexture;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        // Construct the full path once to avoid repeated string operations.
        _fullDirectoryPath = Path.Combine(Application.persistentDataPath, screenshotDirectory);
        // Ensure the directory exists.
        if (!Directory.Exists(_fullDirectoryPath))
        {
            Directory.CreateDirectory(_fullDirectoryPath);
        }
    }

    private void Update()
    {
        if (enableScreenshots && Input.GetKeyDown(screenshotKey))
        {
            // We use 'async void' here, which is generally discouraged, but acceptable
            // for top-level "fire-and-forget" event handlers like this.
            TakeScreenshotAsync();
        }
    }

    private void OnDestroy()
    {
        // Clean up cached objects to release memory when the manager is destroyed.
        if (_cachedTexture != null)
        {
            Destroy(_cachedTexture);
            _cachedTexture = null;
        }
        if (_cachedRenderTexture != null)
        {
            Destroy(_cachedRenderTexture);
            _cachedRenderTexture = null;
        }
    }
    #endregion

    #region Public API
    /// <summary>
    /// Captures the entire screen at its current resolution and saves it asynchronously.
    /// </summary>
    /// <param name="customFilename">Optional custom filename (without extension).</param>
    public async void TakeScreenshotAsync(string customFilename = null)
    {
        if (!enableScreenshots) return;
        
        // Use ScreenCapture for the simplest, full-screen case.
        string filename = GenerateFilename(customFilename);
        string fullPath = Path.Combine(_fullDirectoryPath, filename);
        
        ScreenCapture.CaptureScreenshot(fullPath);
        
        // Even though CaptureScreenshot is synchronous, we wait a frame to ensure the file is written
        // before logging and invoking events.
        await Task.Yield();
        PostCaptureActions(fullPath, filename);
    }

    /// <summary>
    /// Captures a view from a specific camera at a given resolution and saves it asynchronously.
    /// </summary>
    /// <param name="cameraToCapture">The camera to capture from.</param>
    /// <param name="width">The desired width of the screenshot.</param>
    /// <param name="height">The desired height of the screenshot.</param>
    /// <param name="customFilename">Optional custom filename (without extension).</param>
    public async void TakeCustomResolutionScreenshotAsync(Camera cameraToCapture, int width, int height, string customFilename = null)
    {
        if (!enableScreenshots || cameraToCapture == null)
        {
            Debug.LogError("ScreenshotManager: Cannot take screenshot. A valid camera is required.");
            return;
        }
        
        string filename = GenerateFilename(customFilename);
        string fullPath = Path.Combine(_fullDirectoryPath, filename);
        
        // Prepare RenderTexture and Texture2D, reusing them if possible to avoid GC churn.
        PrepareCache(width, height);
        
        // Render the camera's view to our RenderTexture.
        var previousTargetTexture = cameraToCapture.targetTexture;
        var previousActiveRenderTexture = RenderTexture.active;
        cameraToCapture.targetTexture = _cachedRenderTexture;
        RenderTexture.active = _cachedRenderTexture;
        cameraToCapture.Render();
        
        _cachedTexture.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        _cachedTexture.Apply();
        
        // Restore camera and active RenderTexture.
        cameraToCapture.targetTexture = previousTargetTexture;
        RenderTexture.active = previousActiveRenderTexture;
        
        // Asynchronously encode to PNG and write to disk to avoid blocking the main thread.
        byte[] pngBytes = _cachedTexture.EncodeToPNG();
        try
        {
            await File.WriteAllBytesAsync(fullPath, pngBytes);
            PostCaptureActions(fullPath, filename);
        }
        catch (Exception e)
        {
            Debug.LogError($"ScreenshotManager: Failed to save screenshot to {fullPath}. Reason: {e.Message}");
        }
    }
    #endregion

    #region Private Helper Methods
    /// <summary>
    /// Generates a valid and unique filename.
    /// </summary>
    private string GenerateFilename(string baseName = null)
    {
        string name = string.IsNullOrEmpty(baseName) ? filenamePrefix : SanitizeFilename(baseName);
        if (includeTimestamp)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            return $"{name}_{timestamp}.png";
        }
        return $"{name}.png";
    }

    /// <summary>
    /// Actions to perform after the screenshot file has been saved.
    /// </summary>
    private void PostCaptureActions(string path, string filename)
    {
        Debug.Log($"Screenshot saved to: {path}");
        // Use the decoupled event system.
        OnScreenshotSaved?.Invoke(path);
        // Original direct call can be kept or replaced entirely by the event.
        // This is here for compatibility with the original design.
        ShowNotification(filename);
    }

    /// <summary>
    /// Shows a notification using the NotificationSystem.
    /// </summary>
    private void ShowNotification(string filename)
    {
        NotificationSystem.Instance?.ShowNotification(
            "Скриншот сохранен!",
            $"Файл: {filename}", // Corrected string interpolation
            NotificationSystem.NotificationType.Success,
            2f
        );
    }

    /// <summary>
    /// Removes invalid characters from a potential filename.
    /// </summary>
    private string SanitizeFilename(string name)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var sb = new StringBuilder();
        foreach (char c in name)
        {
            if (!Array.Exists(invalidChars, invalid => invalid == c))
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    /// <summary>
    /// Prepares and caches a RenderTexture and Texture2D of the specified size to avoid runtime allocation.
    /// </summary>
    private void PrepareCache(int width, int height)
    {
        if (_cachedRenderTexture == null || _cachedRenderTexture.width != width || _cachedRenderTexture.height != height)
        {
            if (_cachedRenderTexture != null) Destroy(_cachedRenderTexture);
            _cachedRenderTexture = new RenderTexture(width, height, 24);
        }

        if (_cachedTexture == null || _cachedTexture.width != width || _cachedTexture.height != height)
        {
            if (_cachedTexture != null) Destroy(_cachedTexture);
            _cachedTexture = new Texture2D(width, height, TextureFormat.RGB24, false);
        }
    }
    #endregion
}