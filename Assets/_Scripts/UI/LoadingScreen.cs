using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Text;
using TMPro;

/// <summary>
/// Manages a global loading screen for scene transitions and other long operations.
/// Implements a singleton pattern for easy access from any script.
/// </summary>
public class LoadingScreen : MonoBehaviour
{
    #region Singleton
    public static LoadingScreen Instance { get; private set; }
    #endregion

    #region Inspector Fields
    [Header("UI Elements")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider loadingProgressSlider;
    [SerializeField] private TextMeshProUGUI loadingText;
    [SerializeField] private TextMeshProUGUI tipText;
    [SerializeField] private Image backgroundImage;

    [Header("Configuration")]
    [Tooltip("The prefix for the loading status text.")]
    [SerializeField] private string loadingTextPrefix = "Loading...";
    [Tooltip("Tips to be displayed during loading. These should ideally be localization keys.")]
    [SerializeField] private string[] loadingTips;
    [Tooltip("How often the loading tip changes, in seconds.")]
    [SerializeField] private float tipChangeInterval = 5f;
    [Tooltip("The minimum time the loading screen will be displayed, in seconds.")]
    [SerializeField] private float minDisplayTime = 1.5f;
    #endregion

    #region Private State
    private readonly StringBuilder _stringBuilder = new StringBuilder(50);
    private bool _isLoading = false;
    private int _currentTipIndex = -1;
    private Coroutine _tipCoroutine;
    private YieldInstruction _tipWaitInstruction;
    #endregion

    #region Unity Lifecycle
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        _tipWaitInstruction = new WaitForSeconds(tipChangeInterval);
    }

    private void Start()
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
        else
        {
            Debug.LogError("Loading Panel is not assigned in the LoadingScreen script.");
        }
    }
    #endregion

    #region Public API
    /// <summary>
    /// Shows the loading screen and starts loading a new scene asynchronously.
    /// </summary>
    /// <param name="sceneName">The name of the scene to load.</param>
    public void LoadScene(string sceneName)
    {
        if (_isLoading)
        {
            Debug.LogWarning("LoadScene called while another load operation is already in progress.");
            return;
        }
        StartCoroutine(LoadSceneAsync(sceneName));
    }

    /// <summary>
    /// Shows the loading screen for a manual multi-stage loading process.
    /// </summary>
    public void BeginLoading()
    {
        if (_isLoading) return;
        _isLoading = true;
        InitializeLoadingUI();
    }

    /// <summary>
    /// Updates the loading screen progress and status message during a manual loading process.
    /// </summary>
    /// <param name="progress">Progress value between 0 and 1.</param>
    /// <param name="status">The message to display (e.g., "Loading Mods...").</param>
    public void UpdateProgress(float progress, string status)
    {
        if (!_isLoading) return;
        
        if (loadingProgressSlider != null)
        {
            loadingProgressSlider.value = Mathf.Clamp01(progress);
        }
        if (loadingText != null && !string.IsNullOrEmpty(status))
        {
            loadingText.text = status;
        }
    }

    /// <summary>
    /// Hides the loading screen after a manual loading process is complete.
    /// </summary>
    public void EndLoading()
    {
        if (!_isLoading) return;
        CleanupLoadingUI();
    }
    #endregion

    #region Core Logic
    private IEnumerator LoadSceneAsync(string sceneName)
    {
        _isLoading = true;
        InitializeLoadingUI();
        float startTime = Time.realtimeSinceStartup;

        try
        {
            UpdateProgress(0, loadingTextPrefix);

            // yield return null ensures the first frame of the loading screen is rendered before heavy operations begin.
            yield return null;

            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
            asyncLoad.allowSceneActivation = false;

            // Wait until the scene is almost loaded. Unity's async progress stops at 0.9 until activation.
            while (asyncLoad.progress < 0.9f)
            {
                // We map the 0.0-0.9 range to a 0.0-1.0 range for the progress bar.
                float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                _stringBuilder.Clear();
                _stringBuilder.Append(loadingTextPrefix).Append(' ').Append(Mathf.RoundToInt(progress * 100)).Append('%');
                UpdateProgress(progress, _stringBuilder.ToString());
                yield return null;
            }

            _stringBuilder.Clear();
            _stringBuilder.Append(loadingTextPrefix).Append(" 100%");
            UpdateProgress(1f, _stringBuilder.ToString());

            // Ensure minimum display time to prevent jarringly fast loads.
            float elapsedTime = Time.realtimeSinceStartup - startTime;
            if (elapsedTime < minDisplayTime)
            {
                yield return new WaitForSecondsRealtime(minDisplayTime - elapsedTime);
            }

            asyncLoad.allowSceneActivation = true;
            yield return new WaitUntil(() => asyncLoad.isDone);
        }
        finally
        {
            // This block ensures cleanup happens even if an exception occurs during loading.
            CleanupLoadingUI();
        }
    }

    private IEnumerator ChangeTipsRoutine()
    {
        while (true)
        {
            yield return _tipWaitInstruction;
            CycleTip();
        }
    }
    #endregion

    #region UI Management
    private void InitializeLoadingUI()
    {
        if (loadingPanel != null) loadingPanel.SetActive(true);
        SetInitialTip();
        if (_tipCoroutine != null) StopCoroutine(_tipCoroutine);
        _tipCoroutine = StartCoroutine(ChangeTipsRoutine());
    }

    private void CleanupLoadingUI()
    {
        if (_tipCoroutine != null) StopCoroutine(_tipCoroutine);
        _tipCoroutine = null;
        if (loadingPanel != null) loadingPanel.SetActive(false);
        _isLoading = false;
    }

    private void SetInitialTip()
    {
        if (tipText != null && loadingTips != null && loadingTips.Length > 0)
        {
            _currentTipIndex = Random.Range(0, loadingTips.Length);
            tipText.text = loadingTips[_currentTipIndex];
        }
    }

    private void CycleTip()
    {
        if (tipText == null || loadingTips == null || loadingTips.Length <= 1)
        {
            return;
        }

        // Find a new random index that is different from the current one.
        // This is guaranteed to terminate and is more efficient than a while loop.
        int newTipIndex = _currentTipIndex;
        do
        {
            newTipIndex = Random.Range(0, loadingTips.Length);
        } while (newTipIndex == _currentTipIndex);

        _currentTipIndex = newTipIndex;
        tipText.text = loadingTips[_currentTipIndex];
    }
    #endregion
}