using UnityEngine;

// Класс для хранения и управления настройками игры (графика, звук, управление).
[CreateAssetMenu(fileName = "GameSettings", menuName = "Game/Game Settings")]
public class GameSettings : ScriptableObject
{
    // Graphics Settings
    public int resolutionIndex;
    public int textureQuality = 2; // Medium
    public int shadowQuality = 2; // Medium
    public int modelQuality = 1; // Medium
    public int particleQuality = 1; // Medium
    public int shaderQuality = 1; // Medium
    public int filteringMode = 2; // Trilinear
    public bool vSyncEnabled = true;
    public int fullscreenMode = 0; // Fullscreen

    // Audio Settings
    public float masterVolume = 1f;
    public float musicVolume = 1f;
    public float sfxVolume = 1f;
    public float environmentVolume = 1f;
    public float effectsVolume = 1f;

    // Controls Settings
    public float mouseSensitivity = 1f;
    
    // Language Settings
    public int languageIndex = 0; // 0 = English, 1 = Russian

    public void SaveSettings()
    {
        // Graphics Settings
        PlayerPrefs.SetInt("ResolutionIndex", resolutionIndex);
        PlayerPrefs.SetInt("TextureQuality", textureQuality);
        PlayerPrefs.SetInt("ShadowQuality", shadowQuality);
        PlayerPrefs.SetInt("ModelQuality", modelQuality);
        PlayerPrefs.SetInt("ParticleQuality", particleQuality);
        PlayerPrefs.SetInt("ShaderQuality", shaderQuality);
        PlayerPrefs.SetInt("FilteringMode", filteringMode);
        PlayerPrefs.SetInt("VSyncEnabled", vSyncEnabled ? 1 : 0);
        PlayerPrefs.SetInt("FullscreenMode", fullscreenMode);
        
        // Audio Settings
        PlayerPrefs.SetFloat("MasterVolume", masterVolume);
        PlayerPrefs.SetFloat("MusicVolume", musicVolume);
        PlayerPrefs.SetFloat("SfxVolume", sfxVolume);
        PlayerPrefs.SetFloat("EnvironmentVolume", environmentVolume);
        PlayerPrefs.SetFloat("EffectsVolume", effectsVolume);
        
        // Controls Settings
        PlayerPrefs.SetFloat("MouseSensitivity", mouseSensitivity);
        
        // Language Settings
        PlayerPrefs.SetInt("LanguageIndex", languageIndex);
        
        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        // Graphics Settings
        resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", 0);
        textureQuality = PlayerPrefs.GetInt("TextureQuality", 2);
        shadowQuality = PlayerPrefs.GetInt("ShadowQuality", 2);
        modelQuality = PlayerPrefs.GetInt("ModelQuality", 1);
        particleQuality = PlayerPrefs.GetInt("ParticleQuality", 1);
        shaderQuality = PlayerPrefs.GetInt("ShaderQuality", 1);
        filteringMode = PlayerPrefs.GetInt("FilteringMode", 2);
        vSyncEnabled = PlayerPrefs.GetInt("VSyncEnabled", 1) == 1;
        fullscreenMode = PlayerPrefs.GetInt("FullscreenMode", 0);
        
        // Audio Settings
        masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1f);
        sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 1f);
        environmentVolume = PlayerPrefs.GetFloat("EnvironmentVolume", 1f);
        effectsVolume = PlayerPrefs.GetFloat("EffectsVolume", 1f);
        
        // Controls Settings
        mouseSensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 1f);
        
        // Language Settings
        languageIndex = PlayerPrefs.GetInt("LanguageIndex", 0);
    }
}