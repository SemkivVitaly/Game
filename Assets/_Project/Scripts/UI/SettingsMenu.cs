using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

// Управляет меню настроек
public class SettingsMenu : MonoBehaviour
{
    public GameSettings settings;

    // Graphics Settings
    public Dropdown resolutionDropdown;
    public Dropdown textureQualityDropdown;
    public Dropdown shadowQualityDropdown;
    public Dropdown modelQualityDropdown;
    public Dropdown particleQualityDropdown;
    public Dropdown shaderQualityDropdown;
    public Dropdown filteringModeDropdown;
    public Toggle vSyncToggle;
    public Dropdown fullscreenModeDropdown;

    // Audio Settings
    public Slider masterVolumeSlider;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Slider environmentVolumeSlider;
    public Slider effectsVolumeSlider;

    // Controls Settings
    public Slider mouseSensitivitySlider;
    public Button rebindKeysButton;

    // Language Settings
    public Dropdown languageDropdown;

    private Resolution[] resolutions;
    
    private void Start()
    {
        LoadSettings();
        SetupGraphicsSettings();
        SetupAudioSettings();
        SetupControlsSettings();
        SetupLanguageSettings();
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
        }
        
        // Texture quality dropdown
        if (textureQualityDropdown != null)
        {
            textureQualityDropdown.ClearOptions();
            List<string> textureOptions = new List<string> { "Low", "Medium", "High", "Ultra" };
            textureQualityDropdown.AddOptions(textureOptions);
            textureQualityDropdown.value = settings.textureQuality;
        }
        
        // Shadow quality dropdown
        if (shadowQualityDropdown != null)
        {
            shadowQualityDropdown.ClearOptions();
            List<string> shadowOptions = new List<string> { "Disable", "Low", "Medium", "High" };
            shadowQualityDropdown.AddOptions(shadowOptions);
            shadowQualityDropdown.value = settings.shadowQuality;
        }
        
        // Other quality settings
        if (modelQualityDropdown != null)
        {
            modelQualityDropdown.ClearOptions();
            List<string> modelOptions = new List<string> { "Low", "Medium", "High" };
            modelQualityDropdown.AddOptions(modelOptions);
            modelQualityDropdown.value = settings.modelQuality;
        }
        
        if (particleQualityDropdown != null)
        {
            particleQualityDropdown.ClearOptions();
            List<string> particleOptions = new List<string> { "Low", "Medium", "High" };
            particleQualityDropdown.AddOptions(particleOptions);
            particleQualityDropdown.value = settings.particleQuality;
        }
        
        if (shaderQualityDropdown != null)
        {
            shaderQualityDropdown.ClearOptions();
            List<string> shaderOptions = new List<string> { "Low", "Medium", "High" };
            shaderQualityDropdown.AddOptions(shaderOptions);
            shaderQualityDropdown.value = settings.shaderQuality;
        }
        
        // Filtering mode dropdown
        if (filteringModeDropdown != null)
        {
            filteringModeDropdown.ClearOptions();
            List<string> filteringOptions = new List<string> { "Point", "Bilinear", "Trilinear", "Anisotropic" };
            filteringModeDropdown.AddOptions(filteringOptions);
            filteringModeDropdown.value = settings.filteringMode;
        }
        
        // VSync toggle
        if (vSyncToggle != null)
        {
            vSyncToggle.isOn = settings.vSyncEnabled;
        }
        
        // Fullscreen mode dropdown
        if (fullscreenModeDropdown != null)
        {
            fullscreenModeDropdown.ClearOptions();
            List<string> fullscreenOptions = new List<string> { "Fullscreen", "Windowed", "Borderless" };
            fullscreenModeDropdown.AddOptions(fullscreenOptions);
            fullscreenModeDropdown.value = settings.fullscreenMode;
        }
    }

    private void SetupAudioSettings()
    {
        if (masterVolumeSlider != null)
            masterVolumeSlider.value = settings.masterVolume;
            
        if (musicVolumeSlider != null)
            musicVolumeSlider.value = settings.musicVolume;
            
        if (sfxVolumeSlider != null)
            sfxVolumeSlider.value = settings.sfxVolume;
            
        if (environmentVolumeSlider != null)
            environmentVolumeSlider.value = settings.environmentVolume;
            
        if (effectsVolumeSlider != null)
            effectsVolumeSlider.value = settings.effectsVolume;
    }

    private void SetupControlsSettings()
    {
        if (mouseSensitivitySlider != null)
            mouseSensitivitySlider.value = settings.mouseSensitivity;
    }

    private void SetupLanguageSettings()
    {
        if (languageDropdown != null)
        {
            languageDropdown.ClearOptions();
            List<string> languageOptions = new List<string> { "English", "Russian" };
            languageDropdown.AddOptions(languageOptions);
            languageDropdown.value = settings.languageIndex;
        }
    }

    // Graphics Settings Methods
    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex >= 0 && resolutionIndex < resolutions.Length)
        {
            Resolution resolution = resolutions[resolutionIndex];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
            settings.resolutionIndex = resolutionIndex;
        }
    }
    
    public void SetTextureQuality(int qualityIndex)
    {
        QualitySettings.globalTextureMipmapLimit = 3 - qualityIndex;
        settings.textureQuality = qualityIndex;
    }
    
    public void SetShadowQuality(int qualityIndex)
    {
        switch (qualityIndex)
        {
            case 0: // Disable
                QualitySettings.shadows = ShadowQuality.Disable;
                break;
            case 1: // Low
                QualitySettings.shadows = ShadowQuality.HardOnly;
                break;
            case 2: // Medium
            case 3: // High
                QualitySettings.shadows = ShadowQuality.All;
                break;
        }
        settings.shadowQuality = qualityIndex;
    }
    
    public void SetModelQuality(int qualityIndex)
    {
        settings.modelQuality = qualityIndex;
    }
    
    public void SetParticleQuality(int qualityIndex)
    {
        settings.particleQuality = qualityIndex;
    }
    
    public void SetShaderQuality(int qualityIndex)
    {
        settings.shaderQuality = qualityIndex;
    }
    
    public void SetFilteringMode(int modeIndex)
    {
        settings.filteringMode = modeIndex;
    }
    
    public void SetVSync(bool enabled)
    {
        QualitySettings.vSyncCount = enabled ? 1 : 0;
        settings.vSyncEnabled = enabled;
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
        settings.fullscreenMode = modeIndex;
    }

    // Audio Settings Methods
    public void SetMasterVolume(float volume)
    {
        settings.masterVolume = volume;
        AudioManager.Instance?.SetMasterVolume(volume);
    }
    
    public void SetMusicVolume(float volume)
    {
        settings.musicVolume = volume;
        AudioManager.Instance?.SetMusicVolume(volume);
    }
    
    public void SetSfxVolume(float volume)
    {
        settings.sfxVolume = volume;
        AudioManager.Instance?.SetSfxVolume(volume);
    }
    
    public void SetEnvironmentVolume(float volume)
    {
        settings.environmentVolume = volume;
    }
    
    public void SetEffectsVolume(float volume)
    {
        settings.effectsVolume = volume;
    }

    // Controls Settings Methods
    public void SetMouseSensitivity(float sensitivity)
    {
        settings.mouseSensitivity = sensitivity;
    }
    
    public void OnRebindKeysClicked()
    {
        // Open key rebinding UI
    }

    // Language Settings Methods
    public void SetLanguage(int languageIndex)
    {
        settings.languageIndex = languageIndex;
        // Apply language change
    }

    public void SaveSettings()
    {
        settings.SaveSettings();
    }
    
    public void LoadSettings()
    {
        settings.LoadSettings();
    }
    
    public void OnSaveSettingsClicked()
    {
        SaveSettings();
    }
    
    public void OnBackClicked()
    {
        // Return to main menu
        gameObject.SetActive(false);
    }
}