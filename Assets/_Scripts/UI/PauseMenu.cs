using UnityEngine;
using UnityEngine.Assertions;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Panels")]
    [Tooltip("The main pause menu panel.")]
    [SerializeField] private GameObject pausePanel;
    [Tooltip("The settings panel, accessible from the pause menu.")]
    [SerializeField] private GameObject settingsPanel;

    [Header("Dependencies")]
    [Tooltip("Reference to the SettingsManager for volume controls.")]
    [SerializeField] private SettingsManager settingsManager;
    [Tooltip("Reference to the SaveManager for game state operations.")]
    [SerializeField] private SaveManager saveManager;

    // A static property allows any script to easily check if the game is paused.
    // The private setter ensures only this class can change the state.
    public static bool IsGamePaused { get; private set; }

    private const string MainMenuSceneName = "MainMenu";

    private void Awake()
    {
        // Fail-fast validation to ensure all dependencies are assigned in the Inspector.
        // This helps catch setup errors early during development.
        Assert.IsNotNull(pausePanel, $"{nameof(pausePanel)} is not assigned.");
        Assert.IsNotNull(settingsPanel, $"{nameof(settingsPanel)} is not assigned.");
        Assert.IsNotNull(settingsManager, $"{nameof(settingsManager)} is not assigned.");
        Assert.IsNotNull(saveManager, $"{nameof(saveManager)} is not assigned.");
    }

    private void Start()
    {
        // Ensure UI is hidden and the game is not paused on start.
        pausePanel.SetActive(false);
        settingsPanel.SetActive(false);
        IsGamePaused = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        SetPauseState(!IsGamePaused);
    }

    private void SetPauseState(bool shouldPause)
    {
        IsGamePaused = shouldPause;
        pausePanel.SetActive(IsGamePaused);
        Time.timeScale = IsGamePaused ? 0f : 1f;
        UpdateCursorState(IsGamePaused);

        // Always hide the settings panel when the pause state changes, 
        // ensuring a clean state when pausing/resuming.
        if (settingsPanel.activeSelf)
        {
            settingsPanel.SetActive(false);
        }
    }

    private void UpdateCursorState(bool isVisible)
    {
        Cursor.visible = isVisible;
        Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
    }

    // --- UI Button Handlers ---

    public void OnResumeButton()
    {
        SetPauseState(false);
    }

    public void OnSettingsButton()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void OnSaveGameButton()
    {
        saveManager.SaveGame();
    }

    public void OnLoadGameButton()
    {
        saveManager.LoadGame();
    }

    public void OnMainMenuButton()
    {
        // Ensure time scale is restored before leaving the scene.
        Time.timeScale = 1f;
        IsGamePaused = false;
        SceneManager.LoadScene(MainMenuSceneName);
    }

    public void OnQuitButton()
    {
        Debug.Log("Quitting game...");
#if UNITY_EDITOR
        // Special command to stop play mode in the editor.
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // This will be used in a built game.
        Application.Quit();
#endif
    }

    // --- Settings Panel Button Handlers ---

    public void OnBackFromSettingsButton()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void OnMasterVolumeChanged(float volume)
    {
        settingsManager.SetMasterVolume(volume);
    }

    public void OnMusicVolumeChanged(float volume)
    {
        settingsManager.SetMusicVolume(volume);
    }

    public void OnSFXVolumeChanged(float volume)
    {
        settingsManager.SetSFXVolume(volume);
    }
}