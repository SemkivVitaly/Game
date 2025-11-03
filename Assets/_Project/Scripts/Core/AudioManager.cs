using UnityEngine;
using UnityEngine.Audio;

// Управляет аудио системой игры
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;
    
    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource environmentSource;
    [SerializeField] private AudioSource effectsSource;
    
    [Header("Volume Settings")]
    [SerializeField] private float masterVolume = 1f;
    [SerializeField] private float musicVolume = 1f;
    [SerializeField] private float sfxVolume = 1f;
    [SerializeField] private float environmentVolume = 1f;
    [SerializeField] private float effectsVolume = 1f;
    
    private void Awake()
    {
        // Singleton pattern
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
        
        // Initialize audio sources if not assigned
        InitializeAudioSources();
    }
    
    private void Start()
    {
        // Apply initial volume settings
        ApplyVolumeSettings();
    }
    
    private void InitializeAudioSources()
    {
        // Create audio sources if they don't exist
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.loop = true;
        }
        
        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
        }
        
        if (environmentSource == null)
        {
            GameObject envObj = new GameObject("EnvironmentSource");
            envObj.transform.SetParent(transform);
            environmentSource = envObj.AddComponent<AudioSource>();
            environmentSource.loop = true;
        }
        
        if (effectsSource == null)
        {
            GameObject effectsObj = new GameObject("EffectsSource");
            effectsObj.transform.SetParent(transform);
            effectsSource = effectsObj.AddComponent<AudioSource>();
        }
    }
    
    private void ApplyVolumeSettings()
    {
        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSfxVolume(sfxVolume);
        SetEnvironmentVolume(environmentVolume);
        SetEffectsVolume(effectsVolume);
    }
    
    // Volume control methods
    public void SetMasterVolume(float volume)
    {
        masterVolume = Mathf.Clamp01(volume);
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MasterVolume", Mathf.Log10(masterVolume) * 20);
        }
        else
        {
            AudioListener.volume = masterVolume;
        }
    }
    
    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("MusicVolume", Mathf.Log10(musicVolume) * 20);
        }
        
        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }
    }
    
    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("SFXVolume", Mathf.Log10(sfxVolume) * 20);
        }
        
        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
    
    public void SetEnvironmentVolume(float volume)
    {
        environmentVolume = Mathf.Clamp01(volume);
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("EnvironmentVolume", Mathf.Log10(environmentVolume) * 20);
        }
        
        if (environmentSource != null)
        {
            environmentSource.volume = environmentVolume;
        }
    }
    
    public void SetEffectsVolume(float volume)
    {
        effectsVolume = Mathf.Clamp01(volume);
        
        if (audioMixer != null)
        {
            audioMixer.SetFloat("EffectsVolume", Mathf.Log10(effectsVolume) * 20);
        }
        
        if (effectsSource != null)
        {
            effectsSource.volume = effectsVolume;
        }
    }
    
    // Audio playback methods
    public void PlayMusic(AudioClip clip)
    {
        if (musicSource != null && clip != null)
        {
            musicSource.clip = clip;
            musicSource.Play();
        }
    }
    
    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    
    public void PlayEnvironmentSound(AudioClip clip)
    {
        if (environmentSource != null && clip != null)
        {
            environmentSource.clip = clip;
            environmentSource.Play();
        }
    }
    
    public void PlayEffect(AudioClip clip)
    {
        if (effectsSource != null && clip != null)
        {
            effectsSource.PlayOneShot(clip);
        }
    }
    
    // Audio control methods
    public void StopMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }
    
    public void PauseMusic()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Pause();
        }
    }
    
    public void ResumeMusic()
    {
        if (musicSource != null && !musicSource.isPlaying)
        {
            musicSource.UnPause();
        }
    }
    
    // Get current volume levels
    public float GetMasterVolume() => masterVolume;
    public float GetMusicVolume() => musicVolume;
    public float GetSfxVolume() => sfxVolume;
    public float GetEnvironmentVolume() => environmentVolume;
    public float GetEffectsVolume() => effectsVolume;
    
    // Check if audio is playing
    public bool IsMusicPlaying() => musicSource != null && musicSource.isPlaying;
    public bool IsEnvironmentPlaying() => environmentSource != null && environmentSource.isPlaying;
}