using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using System.Collections.Generic;
using System.Linq;
using TMPro;

public class OptionsMenuUI : MonoBehaviour
{
    #region Constants
    private const string KEY_AUTOSAVE = "Settings_AutosaveInterval";
    // ... другие ключи
    #endregion

    #region UI Panels
    [Header("UI Panels")]
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private GameObject graphicsPanel;
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject gameplayPanel;
    private List<GameObject> _allPanels;
    #endregion

    #region Graphics Settings
    [Header("Graphics Settings")]
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown textureFilteringDropdown;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private Toggle vsyncToggle;
    [SerializeField] private Slider fovSlider;
    [SerializeField] private TMP_Text fovValueText;
    #endregion

    #region Audio Settings
    [Header("Audio Settings")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider ambientVolumeSlider;
    [SerializeField] private TMP_Text masterVolumeValueText;
    [SerializeField] private TMP_Text musicVolumeValueText;
    [SerializeField] private TMP_Text sfxValueText;
    [SerializeField] private TMP_Text ambientValueText;
    #endregion

    #region Controls Settings
    [Header("Controls Settings")]
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private Toggle invertYToggle;
    [SerializeField] private TMP_Text mouseSensitivityValueText;
    // TODO: UI для привязки клавиш
    #endregion

    #region Gameplay Settings
    [Header("Gameplay Settings")]
    [SerializeField] private Toggle tutorialToggle;
    [SerializeField] private Toggle subtitlesToggle;
    [SerializeField] private TMP_Dropdown languageDropdown;
    [SerializeField] private TMP_Dropdown autosaveDropdown; // Заменено на Dropdown
    #endregion

    #region Buttons
    [Header("Buttons")]
    [SerializeField] private Button graphicsButton;
    [SerializeField] private Button audioButton;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button gameplayButton;
    [SerializeField] private Button applyButton;
    [SerializeField] private Button backButton;
    #endregion

    #region References
    [Header("References")]
    [SerializeField] private SettingsManager settingsManager;
    [SerializeField] private AudioMixer audioMixer;
    #endregion

    private Resolution[] _resolutions;
    private Camera _mainCamera;

    private void Awake()
    {
        _mainCamera = Camera.main;
        _allPanels = new List<GameObject> { graphicsPanel, audioPanel, controlsPanel, gameplayPanel };
        RegisterListeners();
    }

    private void Start()
    {
        optionsPanel.SetActive(false);
        InitializeUI();
        LoadAndApplySettings();
    }

    private void OnDestroy()
    {
        UnregisterListeners();
    }
    
    private void InitializeUI()
    {
        PopulateResolutionsDropdown();
        // ... другие инициализации
    }

    #region Public Methods
    public void ShowOptionsUI()
    {
        optionsPanel.SetActive(true);
        LoadSettingsIntoUI();
    }

    public void HideOptionsUI()
    {
        optionsPanel.SetActive(false);
    }
    #endregion

    #region Settings Logic
    private void LoadAndApplySettings()
    {
        LoadSettingsIntoUI();
        ApplySettings();
    }

    private void ApplyAndSaveSettings()
    {
        ApplySettings();
        SaveSettings();
        Debug.Log("Settings Applied and Saved!");
    }

    private void LoadSettingsIntoUI()
    {
        // ... загрузка других настроек

        // Gameplay
        autosaveDropdown.value = PlayerPrefs.GetInt(KEY_AUTOSAVE, 1); // 1 = 10 минут по умолчанию
    }

    private void ApplySettings()
    {
        // ... применение других настроек

        // Gameplay
        float interval = GetAutoSaveIntervalFromDropdown(autosaveDropdown.value);
        SaveManager.Instance?.SetAutoSaveInterval(interval);
    }

    private void SaveSettings()
    {
        // ... сохранение других настроек
        
        PlayerPrefs.SetInt(KEY_AUTOSAVE, autosaveDropdown.value);
        PlayerPrefs.Save();
    }
    #endregion

    #region Helper Methods
    private float GetAutoSaveIntervalFromDropdown(int index)
    {
        return index switch
        {
            0 => 0,       // Отключено
            1 => 5f,     // 5 минут
            2 => 10f,    // 10 минут
            3 => 15f,    // 15 минут
            _ => 10f
        };
    }

    private void ShowPanel(GameObject panelToShow)
    {
        foreach (var panel in _allPanels) panel?.SetActive(false);
        panelToShow?.SetActive(true);
    }

    private void PopulateResolutionsDropdown()
    {
        if (resolutionDropdown == null) return;
        _resolutions = Screen.resolutions.Select(res => new Resolution { width = res.width, height = res.height }).Distinct().ToArray();
        resolutionDropdown.ClearOptions();
        List<string> options = _resolutions.Select(res => $"{res.width} x {res.height}").ToList();
        resolutionDropdown.AddOptions(options);
    }

    // ... остальные методы-хелперы и регистрация/отписка слушателей ...
    private void RegisterListeners() { /* ... */ }
    private void UnregisterListeners() { /* ... */ }
    
    #endregion
}