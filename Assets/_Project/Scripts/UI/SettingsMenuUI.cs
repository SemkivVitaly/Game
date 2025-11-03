using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

// Управляет UI меню настроек
public class SettingsMenuUI : MonoBehaviour
{
    [Header("Main Menu")]
    [SerializeField] private GameObject mainSettingsPanel;
    [SerializeField] private Button graphicsButton;
    [SerializeField] private Button audioButton;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button languageButton;
    [SerializeField] private Button saveButton;
    [SerializeField] private Button backButton;
    
    [Header("Graphics Settings")]
    [SerializeField] private GameObject graphicsPanel;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown textureQualityDropdown;
    [SerializeField] private TMP_Dropdown shadowQualityDropdown;
    [SerializeField] private TMP_Dropdown modelQualityDropdown;
    [SerializeField] private TMP_Dropdown particleQualityDropdown;
    [SerializeField] private TMP_Dropdown shaderQualityDropdown;
    [SerializeField] private TMP_Dropdown filteringModeDropdown;
    [SerializeField] private Toggle vSyncToggle;
    [SerializeField] private TMP_Dropdown fullscreenModeDropdown;
    [SerializeField] private Button graphicsBackButton;
    
    [Header("Audio Settings")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider environmentVolumeSlider;
    [SerializeField] private Slider effectsVolumeSlider;
    [SerializeField] private Button audioBackButton;
    
    [Header("Controls Settings")]
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private Button rebindKeysButton;
    [SerializeField] private Button controlsBackButton;
    
    [Header("Language Settings")]
    [SerializeField] private GameObject languagePanel;
    [SerializeField] private TMP_Dropdown languageDropdown;
    [SerializeField] private Button languageBackButton;
    
    [Header("References")]
    [SerializeField] private GameSettings gameSettings;
    
    private Resolution[] resolutions;
    
    private void Start()
    {
        SetupUI();
        LoadSettings();
    }
    
    private void SetupUI()
    {
        // Setup main menu buttons
        if (graphicsButton != null)
            graphicsButton.onClick.AddListener(ShowGraphicsSettings);
            
        if (audioButton != null)
            audioButton.onClick.AddListener(ShowAudioSettings);
            
        if (controlsButton != null)
            controlsButton.onClick.AddListener(ShowControlsSettings);
            
        if (languageButton != null)
            languageButton.onClick.AddListener(ShowLanguageSettings);
            
        if (saveButton != null)
            saveButton.onClick.AddListener(SaveSettings);
            
        if (backButton != null)
            backButton.onClick.AddListener(OnBackClicked);
            
        // Setup graphics panel
        if (graphicsBackButton != null)
            graphicsBackButton.onClick.AddListener(ShowMainSettings);
            
        SetupGraphicsSettings();
        
        // Setup audio panel
        if (audioBackButton != null)
            audioBackButton.onClick.AddListener(ShowMainSettings);
            
        SetupAudioSettings();
        
        // Setup controls panel
        if (controlsBackButton != null)
            controlsBackButton.onClick.AddListener(ShowMainSettings);
            
        if (rebindKeysButton != null)
            rebindKeysButton.onClick.AddListener(OnRebindKeysClicked);
            
        SetupControlsSettings();
        
        // Setup language panel
        if (languageBackButton != null)
            languageBackButton.onClick.AddListener(ShowMainSettings);
            
        SetupLanguageSettings();
        
        // Show main settings by default
        ShowMainSettings();
    }
    
    private void SetupGraphicsSettings()
    {
        // Resolution dropdown
        if (resolutionDropdown != null)
        {
            resolutions = Screen.resolutions;
            resolutionDropdown.ClearOptions();
            
            List<string> resolutionOptions = new List<string>();
            int currentResolutionIndex = 0;
            
            for (int i = 0; i < resolutions.Length; i++)
            {
                string option = resolutions[i].width + " x " + resolutions[i].height;
                resolutionOptions.Add(option);
                
                if (resolutions[i].width == Screen.currentResolution.width &&
                    resolutions[i].height == Screen.currentResolution.height)
                {
                    currentResolutionIndex = i;
                }
            }
            
            resolutionDropdown.AddOptions(resolutionOptions);
            resolutionDropdown.value = currentResolutionIndex;
            resolutionDropdown.RefreshShownValue();
            resolutionDropdown.onValueChanged.AddListener(SetResolution);
        }
        
        // Texture quality dropdown
        if (textureQualityDropdown != null)
        {
            textureQualityDropdown.ClearOptions();
            List<string> textureOptions = new List<string> { "Low", "Medium", "High", "Ultra" };
            textureQualityDropdown.AddOptions(textureOptions);
            textureQualityDropdown.onValueChanged.AddListener(SetTextureQuality);
        }
        
        // Shadow quality dropdown
        if (shadowQualityDropdown != null)
        {
            shadowQualityDropdown.ClearOptions();
            List<string> shadowOptions = new List<string> { "Disable", "Low", "Medium", "High" };
            shadowQualityDropdown.AddOptions(shadowOptions);
            shadowQualityDropdown.onValueChanged.AddListener(SetShadowQuality);
        }
        
        // Model quality dropdown
        if (modelQualityDropdown != null)
        {
            modelQualityDropdown.ClearOptions();
            List<string> modelOptions = new List<string> { "Low", "Medium", "High" };
            modelQualityDropdown.AddOptions(modelOptions);
            modelQualityDropdown.onValueChanged.AddListener(SetModelQuality);
        }
        
        // Particle quality dropdown
        if (particleQualityDropdown != null)
        {
            particleQualityDropdown.ClearOptions();
            List<string> particleOptions = new List<string> { "Low", "Medium", "High" };
            particleQualityDropdown.AddOptions(particleOptions);
            particleQualityDropdown.onValueChanged.AddListener(SetParticleQuality);
        }
        
        // Shader quality dropdown
        if (shaderQualityDropdown != null)
        {
            shaderQualityDropdown.ClearOptions();
            List<string> shaderOptions = new List<string> { "Low", "Medium", "High" };
            shaderQualityDropdown.AddOptions(shaderOptions);
            shaderQualityDropdown.onValueChanged.AddListener(SetShaderQuality);
        }
        
        // Filtering mode dropdown
        if (filteringModeDropdown != null)
        {
            filteringModeDropdown.ClearOptions();
            List<string> filteringOptions = new List<string> { "Point", "Bilinear", "Trilinear", "Anisotropic" };
            filteringModeDropdown.AddOptions(filteringOptions);
            filteringModeDropdown.onValueChanged.AddListener(SetFilteringMode);
        }
        
        // VSync toggle
        if (vSyncToggle != null)
        {
            vSyncToggle.onValueChanged.AddListener(SetVSync);
        }
        
        // Fullscreen mode dropdown
        if (fullscreenModeDropdown != null)
        {
            fullscreenModeDropdown.ClearOptions();
            List<string> fullscreenOptions = new List<string> { "Fullscreen", "Windowed", "Borderless" };
            fullscreenModeDropdown.AddOptions(fullscreenOptions);
            fullscreenModeDropdown.onValueChanged.AddListener(SetFullscreenMode);
        }
    }
    
    private void SetupAudioSettings()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
            
        if (musicVolumeSlider != null)
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
            
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.onValueChanged.AddListener(SetSfxVolume);
            
        if (environmentVolumeSlider != null)
            environmentVolumeSlider.onValueChanged.AddListener(SetEnvironmentVolume);
            
        if (effectsVolumeSlider != null)
            effectsVolumeSlider.onValueChanged.AddListener(SetEffectsVolume);
    }
    
    private void SetupControlsSettings()
    {
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.onValueChanged.AddListener(SetMouseSensitivity);
    }
    
    private void SetupLanguageSettings()
    {
        if (languageDropdown != null)
        {
            languageDropdown.ClearOptions();
            List<string> languageOptions = new List<string> { "English", "Russian" };
            languageDropdown.AddOptions(languageOptions);
            languageDropdown.onValueChanged.AddListener(SetLanguage);
        }
    }
    
    // Panel navigation methods
    public void ShowMainSettings()
    {
        HideAllPanels();
        if (mainSettingsPanel != null)
            mainSettingsPanel.SetActive(true);
    }
    
    private void ShowGraphicsSettings()
    {
        HideAllPanels();
        if (graphicsPanel != null)
            graphicsPanel.SetActive(true);
    }
    
    private void ShowAudioSettings()
    {
        HideAllPanels();
        if (audioPanel != null)
            audioPanel.SetActive(true);
    }
    
    private void ShowControlsSettings()
    {
        HideAllPanels();
        if (controlsPanel != null)
            controlsPanel.SetActive(true);
    }
    
    private void ShowLanguageSettings()
    {
        HideAllPanels();
        if (languagePanel != null)
            languagePanel.SetActive(true);
    }
    
    private void HideAllPanels()
    {
        if (mainSettingsPanel != null)
            mainSettingsPanel.SetActive(false);
            
        if (graphicsPanel != null)
            graphicsPanel.SetActive(false);
            
        if (audioPanel != null)
            audioPanel.SetActive(false);
            
        if (controlsPanel != null)
            controlsPanel.SetActive(false);
            
        if (languagePanel != null)
            languagePanel.SetActive(false);
    }
    
    // Graphics settings methods
    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex >= 0 && resolutionIndex < resolutions.Length)
        {
            Resolution resolution = resolutions[resolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
            if (gameSettings != null)
                gameSettings.resolutionIndex = resolutionIndex;
        }
    }
    
    public void SetTextureQuality(int qualityIndex)
    {
        QualitySettings.globalTextureMipmapLimit = 3 - qualityIndex;
        if (gameSettings != null)
            gameSettings.textureQuality = qualityIndex;
    }
    
    public void SetShadowQuality(int qualityIndex)
    {
        switch (qualityIndex)
        {
            case 0: // Disable
                QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
                break;
            case 1: // Low
                QualitySettings.shadows = UnityEngine.ShadowQuality.HardOnly;
                break;
            case 2: // Medium
            case 3: // High
                QualitySettings.shadows = UnityEngine.ShadowQuality.All;
                break;
        }
        if (gameSettings != null)
            gameSettings.shadowQuality = qualityIndex;
    }
    
    public void SetModelQuality(int qualityIndex)
    {
        if (gameSettings != null)
            gameSettings.modelQuality = qualityIndex;
    }
    
    public void SetParticleQuality(int qualityIndex)
    {
        if (gameSettings != null)
            gameSettings.particleQuality = qualityIndex;
    }
    
    public void SetShaderQuality(int qualityIndex)
    {
        if (gameSettings != null)
            gameSettings.shaderQuality = qualityIndex;
    }
    
    public void SetFilteringMode(int modeIndex)
    {
        if (gameSettings != null)
            gameSettings.filteringMode = modeIndex;
    }
    
    public void SetVSync(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        if (gameSettings != null)
            gameSettings.vSyncEnabled = enabled;
    }
    
    public void SetFullscreenMode(int modeIndex)
    {
        switch (modeIndex)
        {
            case 0: // Fullscreen
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1: // Windowed
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
            case 2: // Borderless
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
        }
        if (gameSettings != null)
            gameSettings.fullscreenMode = modeIndex;
    }
    
    // Audio settings methods
    public void SetMasterVolume(float volume)
    {
        if (gameSettings != null)
            gameSettings.masterVolume = volume;
            
        // Apply to audio manager
        AudioManager.Instance?.SetMasterVolume(volume);
    }
    
    public void SetMusicVolume(float volume)
    {
        if (gameSettings != null)
            gameSettings.musicVolume = volume;
            
        // Apply to audio manager
        AudioManager.Instance?.SetMusicVolume(volume);
    }
    
    public void SetSfxVolume(float volume)
    {
        if (gameSettings != null)
            gameSettings.sfxVolume = volume;
            
        // Apply to audio manager
        AudioManager.Instance?.SetSfxVolume(volume);
    }
    
    public void SetEnvironmentVolume(float volume)
    {
        if (gameSettings != null)
            gameSettings.environmentVolume = volume;
    }
    
    public void SetEffectsVolume(float volume)
    {
        if (gameSettings != null)
            gameSettings.effectsVolume = volume;
    }
    
    // Controls settings methods
    public void SetMouseSensitivity(float sensitivity)
    {
        if (gameSettings != null)
            gameSettings.mouseSensitivity = sensitivity;
    }
    
    private void OnRebindKeysClicked()
    {
        // Show key rebinding UI
        Debug.Log("Key rebinding functionality would be implemented here");
    }
    
    // Language settings methods
    public void SetLanguage(int languageIndex)
    {
        if (gameSettings != null)
            gameSettings.languageIndex = languageIndex;
            
        // Apply language change
        ApplyLanguage(languageIndex);
    }
    
    private void ApplyLanguage(int languageIndex)
    {
        string language = languageIndex == 0 ? "English" : "Russian";
        Debug.Log($"Language changed to: {language}");
        
        // In a real implementation, you would load localized text assets here
    }
    
    // Save and load methods
    public void SaveSettings()
    {
        if (gameSettings != null)
        {
            gameSettings.SaveSettings();
            Debug.Log("Settings saved successfully!");
        }
    }
    
    public void LoadSettings()
    {
        if (gameSettings != null)
        {
            gameSettings.LoadSettings();
            ApplySettings();
        }
    }
    
    private void ApplySettings()
    {
        if (gameSettings == null) return;
        
        // Apply graphics settings
        if (resolutionDropdown != null)
            resolutionDropdown.value = gameSettings.resolutionIndex;
            
        if (textureQualityDropdown != null)
            textureQualityDropdown.value = gameSettings.textureQuality;
            
        if (shadowQualityDropdown != null)
            shadowQualityDropdown.value = gameSettings.shadowQuality;
            
        if (modelQualityDropdown != null)
            modelQualityDropdown.value = gameSettings.modelQuality;
            
        if (particleQualityDropdown != null)
            particleQualityDropdown.value = gameSettings.particleQuality;
            
        if (shaderQualityDropdown != null)
            shaderQualityDropdown.value = gameSettings.shaderQuality;
            
        if (filteringModeDropdown != null)
            filteringModeDropdown.value = gameSettings.filteringMode;
            
        if (vSyncToggle != null)
            vSyncToggle.isOn = gameSettings.vSyncEnabled;
            
        if (fullscreenModeDropdown != null)
            fullscreenModeDropdown.value = gameSettings.fullscreenMode;
        
        // Apply audio settings
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = gameSettings.masterVolume;
            
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = gameSettings.musicVolume;
            
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = gameSettings.sfxVolume;
            
        if (environmentVolumeSlider != null)
            environmentVolumeSlider.value = gameSettings.environmentVolume;
            
        if (effectsVolumeSlider != null)
            effectsVolumeSlider.value = gameSettings.effectsVolume;
        
        // Apply controls settings
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.value = gameSettings.mouseSensitivity;
        
        // Apply language settings
        if (languageDropdown != null)
            languageDropdown.value = gameSettings.languageIndex;
    }
    
    // Navigation method
    private void OnBackClicked()
    {
        // Return to main menu
        if (MainMenuManager.Instance != null)
        {
            MainMenuManager.Instance.ShowMainMenu();
        }
    }
    
    // Public methods for external control
    public void Show()
    {
        gameObject.SetActive(true);
        ShowMainSettings();
    }
    
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}