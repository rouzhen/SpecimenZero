using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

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
        SetupButtonListeners();
        ShowMainMenu();
    }

    void SetupButtonListeners()
    {
        // Main Menu Buttons
        if (playButton) playButton.onClick.AddListener(OnPlayButtonClicked);
        if (instructionsButton) instructionsButton.onClick.AddListener(OnInstructionsButtonClicked);
        if (optionsButton) optionsButton.onClick.AddListener(OnOptionsButtonClicked);
        if (quitButton) quitButton.onClick.AddListener(OnQuitButtonClicked);

        // Instructions Return Button
        if (instructionsReturnButton) instructionsReturnButton.onClick.AddListener(ShowMainMenu);

        // Options UI
        if (optionsReturnButton) optionsReturnButton.onClick.AddListener(ShowMainMenu);
        if (musicSlider) musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        if (sfxSlider) sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    // === NAVIGATION ===

    void ShowMainMenu()
    {
        if (mainMenuUI) mainMenuUI.SetActive(true);
        if (instructionsUI) instructionsUI.SetActive(false);
        if (optionsUI) optionsUI.SetActive(false);
    }

    void ShowInstructions()
    {
        if (mainMenuUI) mainMenuUI.SetActive(false);
        if (instructionsUI) instructionsUI.SetActive(true);
        if (optionsUI) optionsUI.SetActive(false);
    }

    void ShowOptions()
    {
        if (mainMenuUI) mainMenuUI.SetActive(false);
        if (instructionsUI) instructionsUI.SetActive(false);
        if (optionsUI) optionsUI.SetActive(true);
    }

    // === BUTTON HANDLERS ===

    void OnPlayButtonClicked()
    {
        if (!string.IsNullOrEmpty(gameSceneName))
        {
            SceneManager.LoadScene(gameSceneName);
        }
        else
        {
            Debug.LogWarning("Game scene name not set!");
        }
    }

    void OnInstructionsButtonClicked()
    {
        ShowInstructions();
    }

    void OnOptionsButtonClicked()
    {
        ShowOptions();
    }

    void OnQuitButtonClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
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
        if (musicSlider) musicSlider.value = musicVolume;
        if (sfxSlider) sfxSlider.value = sfxVolume;

        // Apply volumes to AudioManager
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            audioManager.SetMusicVolume(musicVolume);
            audioManager.SetSFXVolume(sfxVolume);
        }
    }
}