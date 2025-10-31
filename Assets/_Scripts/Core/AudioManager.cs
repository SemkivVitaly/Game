using UnityEngine;
using UnityEngine.Audio;
using System.Collections.Generic;
using System.Linq;

// Assumed Enum for the weather system. Create this file if it doesn't exist.
// public enum WeatherType { Sunny, Rainy, Snowy, Stormy }

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;
}

[System.Serializable]
public class WeatherSound
{
    public WeatherType weatherType;
    public AudioClip ambientClip;
}

[RequireComponent(typeof(AudioSource), typeof(AudioSource), typeof(AudioSource))]
public class AudioManager : MonoBehaviour
{
    // Static instance for Singleton pattern
    public static AudioManager Instance { get; private set; }

    // Mixer parameter names
    private const string MUSIC_VOLUME_PARAM = "MusicVolume";
    private const string SFX_VOLUME_PARAM = "SFXVolume";
    private const string AMBIENT_VOLUME_PARAM = "AmbientVolume";

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource ambientSource;

    [Header("Audio Clip Libraries")]
    [SerializeField] private Sound[] musicLibrary;
    [SerializeField] private Sound[] sfxLibrary;
    [SerializeField] private Sound[] ambientLibrary;
    [SerializeField] private WeatherSound[] weatherSounds;

    private Dictionary<string, AudioClip> _musicClips;
    private Dictionary<string, AudioClip> _sfxClips;
    private Dictionary<string, AudioClip> _ambientClips;
    private Dictionary<WeatherType, AudioClip> _weatherClips;

    private void Awake()
    {
        // Singleton pattern implementation
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Initialize AudioSources
        var sources = GetComponents<AudioSource>();
        musicSource = sources[0];
        sfxSource = sources[1];
        ambientSource = sources[2];

        musicSource.loop = true;
        ambientSource.loop = true;

        // Populate dictionaries for fast, name-based lookups
        _musicClips = musicLibrary.ToDictionary(sound => sound.name, sound => sound.clip);
        _sfxClips = sfxLibrary.ToDictionary(sound => sound.name, sound => sound.clip);
        _ambientClips = ambientLibrary.ToDictionary(sound => sound.name, sound => sound.clip);
        _weatherClips = weatherSounds.ToDictionary(ws => ws.weatherType, ws => ws.ambientClip);
    }

    #region Music
    public void PlayMusic(string clipName, float volume = 1.0f)
    {
        if (_musicClips.TryGetValue(clipName, out AudioClip clip))
        {
            PlayMusic(clip, volume);
        }
        else
        {
            Debug.LogWarning($"Music clip '{clipName}' not found.");
        }
    }

    public void PlayMusic(AudioClip clip, float volume = 1.0f)
    {
        if (musicSource.clip == clip && musicSource.isPlaying) return;

        musicSource.clip = clip;
        musicSource.volume = volume;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop();

    public void SetMusicVolume(float volume) => SetMixerVolume(MUSIC_VOLUME_PARAM, volume);
    #endregion

    #region SFX
    public void PlaySFX(string clipName, float volume = 1.0f, float pitch = 1.0f)
    {
        if (_sfxClips.TryGetValue(clipName, out AudioClip clip))
        {
            PlaySFX(clip, volume, pitch);
        }
        else
        {
            Debug.LogWarning($"SFX clip '{clipName}' not found.");
        }
    }

    public void PlaySFX(AudioClip clip, float volume = 1.0f, float pitch = 1.0f)
    {
        // Set pitch before playing. It will be used by PlayOneShot.
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, volume);
    }

    public void SetSFXVolume(float volume) => SetMixerVolume(SFX_VOLUME_PARAM, volume);
    #endregion

    #region Ambient
    public void PlayAmbient(string clipName, float volume = 1.0f)
    {
        if (_ambientClips.TryGetValue(clipName, out AudioClip clip))
        {
            PlayAmbient(clip, volume);
        }
        else
        {
            Debug.LogWarning($"Ambient clip '{clipName}' not found.");
        }
    }

    public void PlayAmbient(AudioClip clip, float volume = 1.0f)
    {
        if (ambientSource.clip == clip && ambientSource.isPlaying) return;

        ambientSource.clip = clip;
        ambientSource.volume = volume;
        ambientSource.Play();
    }

    public void StopAmbient() => ambientSource.Stop();

    public void SetAmbientVolume(float volume) => SetMixerVolume(AMBIENT_VOLUME_PARAM, volume);
    #endregion

    #region Event-Based Audio
    public void OnWeatherChanged(WeatherType weather)
    {
        if (_weatherClips.TryGetValue(weather, out AudioClip clip))
        {
            PlayAmbient(clip);
        }
        else
        {
            // Default behavior for weather types with no assigned sound (e.g., Sunny)
            StopAmbient();
        }
    }
    #endregion

    private void SetMixerVolume(string parameterName, float volume)
    {
        // Ensure volume is clamped between 0 and 1
        volume = Mathf.Clamp01(volume);

        // Convert linear volume to logarithmic (dB) and set it on the mixer
        // Handle 0 volume explicitly to set it to -80dB (silence)
        float dbVolume = (volume > 0.001f) ? Mathf.Log10(volume) * 20 : -80f;
        audioMixer.SetFloat(parameterName, dbVolume);
    }
}