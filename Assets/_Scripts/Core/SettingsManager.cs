using UnityEngine;
using UnityEngine.Audio;

public class SettingsManager : MonoBehaviour
{
    #region Singleton

    public static SettingsManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadAllSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion

    #region Constants

    // PlayerPrefs Keys
    private const string MasterVolumeKey = "MasterVolume";
    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";
    private const string ShadowQualityKey = "ShadowQuality";
    private const string TextureQualityKey = "TextureQuality";
    private const string AntiAliasingKey = "AntiAliasing";

    // AudioMixer Exposed Parameters
    private const string MasterVolumeParam = "MasterVolume";
    private const string MusicVolumeParam = "MusicVolume";
    private const string SFXVolumeParam = "SFXVolume";

    #endregion

    [Header("Dependencies")]
    [SerializeField] private AudioMixer audioMixer;

    #region Audio Settings

    public void SetMasterVolume(float linearVolume)
    {
        ApplyMasterVolume(linearVolume);
        PlayerPrefs.SetFloat(MasterVolumeKey, Mathf.Clamp01(linearVolume));
    }

    public void SetMusicVolume(float linearVolume)
    {
        ApplyMusicVolume(linearVolume);
        PlayerPrefs.SetFloat(MusicVolumeKey, Mathf.Clamp01(linearVolume));
    }

    public void SetSFXVolume(float linearVolume)
    {
        ApplySFXVolume(linearVolume);
        PlayerPrefs.SetFloat(SFXVolumeKey, Mathf.Clamp01(linearVolume));
    }

    private void ApplyMasterVolume(float linearVolume) => ApplyVolume(MasterVolumeParam, linearVolume);
    private void ApplyMusicVolume(float linearVolume) => ApplyVolume(MusicVolumeParam, linearVolume);
    private void ApplySFXVolume(float linearVolume) => ApplyVolume(SFXVolumeParam, linearVolume);

    private void ApplyVolume(string parameterName, float linearVolume)
    {
        audioMixer.SetFloat(parameterName, ConvertLinearToDecibels(Mathf.Clamp01(linearVolume)));
    }

    private float ConvertLinearToDecibels(float linearVolume)
    {
        // A volume of 0 results in -Infinity from Log10, so we handle this case
        // by returning the mixer's minimum value, -80dB, which is effectively silent.
        return linearVolume > 0.0001f ? Mathf.Log10(linearVolume) * 20f : -80f;
    }

    #endregion

    #region Graphics Settings

    public void SetShadowQuality(int qualityIndex)
    {
        ApplyShadowQuality(qualityIndex);
        PlayerPrefs.SetInt(ShadowQualityKey, qualityIndex);
    }

    public void SetTextureQuality(int qualityIndex)
    {
        ApplyTextureQuality(qualityIndex);
        PlayerPrefs.SetInt(TextureQualityKey, qualityIndex);
    }

    public void SetAntiAliasing(int qualityIndex)
    {
        ApplyAntiAliasing(qualityIndex);
        PlayerPrefs.SetInt(AntiAliasingKey, qualityIndex);
    }

    private void ApplyShadowQuality(int qualityIndex)
    {
        if (System.Enum.IsDefined(typeof(UnityEngine.ShadowQuality), qualityIndex))
        {
            QualitySettings.shadows = (UnityEngine.ShadowQuality)qualityIndex;
        }
        else
        {
            Debug.LogWarning($"Invalid ShadowQuality index: {qualityIndex}");
        }
    }

    private void ApplyTextureQuality(int qualityIndex)
    {
        // 0: Full Res, 1: Half Res, 2: Quarter Res, etc.
        QualitySettings.globalTextureMipmapLimit = qualityIndex;
    }

    private void ApplyAntiAliasing(int qualityIndex)
    {
        // Maps an index (0, 1, 2, 3) to the valid AA values (0, 2, 4, 8)
        int aaValue = qualityIndex switch
        {
            1 => 2,
            2 => 4,
            3 => 8,
            _ => 0
        };
        QualitySettings.antiAliasing = aaValue;
    }

    #endregion

    #region Persistence

    private void LoadAllSettings()
    {
        // Load and apply audio settings without resaving them
        ApplyMasterVolume(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));
        ApplyMusicVolume(PlayerPrefs.GetFloat(MusicVolumeKey, 1f));
        ApplySFXVolume(PlayerPrefs.GetFloat(SFXVolumeKey, 1f));

        // Load and apply graphics settings without resaving them
        ApplyShadowQuality(PlayerPrefs.GetInt(ShadowQualityKey, (int)UnityEngine.ShadowQuality.All));
        ApplyTextureQuality(PlayerPrefs.GetInt(TextureQualityKey, 0));
        ApplyAntiAliasing(PlayerPrefs.GetInt(AntiAliasingKey, 2)); // Default to 4x AA (index 2)
    }

    #endregion
}