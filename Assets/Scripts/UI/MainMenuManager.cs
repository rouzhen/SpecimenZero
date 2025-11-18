using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [Header("Menu Panels")]
    public GameObject mainMenuUI;
    public GameObject instructionsUI;
    public GameObject optionsUI;

    [Header("Main Menu Buttons")]
    public Button playButton;
    public Button instructionsButton;
    public Button optionsButton;
    public Button quitButton;

    [Header("Instructions UI")]
    public Button instructionsReturnButton;

    [Header("Options UI")]
    public Button optionsReturnButton;
    public Slider musicSlider;
    public Slider sfxSlider;

    [Header("Settings")]
    public string gameSceneName = "Tutorial_Level";

    private void Awake()
    {
        LoadSettings();
    }

    // === OPTIONS HANDLERS ===

    void OnMusicVolumeChanged(float value)
    {
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.SetMusicVolume(value);
        }
        PlayerPrefs.SetFloat("MusicVolume", value);
    }

    void OnSFXVolumeChanged(float value)
    {
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.SetSFXVolume(value);
        }
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    void LoadSettings()
    {
        // Load saved volumes from PlayerPrefs with defaults
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        // Set slider values
        if (musicSlider)
            musicSlider.value = musicVolume;
        if (sfxSlider)
            sfxSlider.value = sfxVolume;

        // Apply volumes to AudioManager
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.SetMusicVolume(musicVolume);
            audioManager.SetSFXVolume(sfxVolume);
        }
    }
}
