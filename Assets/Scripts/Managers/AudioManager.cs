using UnityEngine;
using System.Collections.Generic;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Library")]
    public AudioLibrary audioLibrary;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private List<AudioSource> sfxSources = new List<AudioSource>();

    [Header("Settings")]
    [SerializeField] private int maxSFXSources = 30;

    private float masterMusicVolume = 1f;
    private float masterSFXVolume = 1f;

    private static AudioManager instance;

    public static AudioManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = Object.FindFirstObjectByType<AudioManager>();
            }
            return instance;
        }
    }

    void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Initialize()
    {
        // Create music source if not assigned
        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }

        // Create SFX sources pool
        for (int i = sfxSources.Count; i < maxSFXSources; i++)
        {
            GameObject sfxObj = new GameObject($"SFXSource_{i}");
            sfxObj.transform.SetParent(transform);
            AudioSource source = sfxObj.AddComponent<AudioSource>();
            source.playOnAwake = false;
            sfxSources.Add(source);
        }

        // Initialize audio library
        if (audioLibrary != null)
        {
            audioLibrary.Initialize();
        }

        // Load saved volumes
        LoadVolumeSettings();
    }

    // ========== VOLUME CONTROL ==========

    public void SetMusicVolume(float volume)
    {
        masterMusicVolume = Mathf.Clamp01(volume);
        musicSource.volume = masterMusicVolume;
        PlayerPrefs.SetFloat("MusicVolume", masterMusicVolume);
    }

    public void SetSFXVolume(float volume)
    {
        masterSFXVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat("SFXVolume", masterSFXVolume);
    }

    void LoadVolumeSettings()
    {
        masterMusicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        masterSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);

        musicSource.volume = masterMusicVolume;
    }

    // ========== MUSIC PLAYBACK ==========

    public void PlayMusic(string clipName)
    {
        AudioClip clip = audioLibrary.GetClip(clipName);
        if (clip != null)
        {
            musicSource.clip = clip;
            musicSource.volume = masterMusicVolume;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        if (clip != null)
        {
            musicSource.clip = clip;
            musicSource.volume = masterMusicVolume;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PauseMusic()
    {
        musicSource.Pause();
    }

    public void ResumeMusic()
    {
        musicSource.UnPause();
    }

    // ========== SFX PLAYBACK ==========

    public void PlaySFX(string clipName)
    {
        AudioClip clip = audioLibrary.GetClip(clipName);
        if (clip != null)
        {
            PlaySFX(clip);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;

        AudioSource source = GetAvailableSFXSource();
        if (source != null)
        {
            source.PlayOneShot(clip, masterSFXVolume);
        }
    }

    public void PlaySFXAtPoint(string clipName, Vector3 position)
    {
        AudioClip clip = audioLibrary.GetClip(clipName);
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, position, masterSFXVolume);
        }
    }

    AudioSource GetAvailableSFXSource()
    {
        foreach (AudioSource source in sfxSources)
        {
            if (!source.isPlaying)
            {
                return source;
            }
        }

        // If all sources are busy, return the first one
        return sfxSources[0];
    }

    // ========== QUICK ACCESS METHODS ==========

    // Player sounds
    public void PlayJump() => PlaySFX("Jump");
    public void PlayRunning() => PlaySFX("Running");
    public void PlayDragging() => PlaySFX("Dragging");
    public void PlayFloating() => PlaySFX("Floating");
    public void PlayDie() => PlaySFX("Die");

    // Environment sounds
    public void PlayDoorOpen() => PlaySFX("DoorOpen");
    public void PlayDoorClose() => PlaySFX("DoorClose");
    public void PlayButton() => PlaySFX("Button");
    public void PlayFog() => PlaySFX("Fog");
    public void PlayFire() => PlaySFX("Fire");

    // UI sounds
    public void PlaySwapping() => PlaySFX("Swapping");
    public void PlayClickButton() => PlaySFX("ClickButton");

    // Music
    public void PlayBackgroundMusic() => PlayMusic("BackgroundMusic");
    public void PlayMainMenuMusic() => PlayMusic("MainMenuMusic");
}