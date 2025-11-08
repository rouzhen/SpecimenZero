using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("HUD Buttons")]
    public Button pauseButton;
    public Button muteButton;
    public Button bookButton;

    [Header("HUD Counters")]
    public TextMeshProUGUI keyCounterText;
    public TextMeshProUGUI memoryOrbCounterText;

    [Header("Panels")]
    public GameObject gameUI;
    public GameObject infoUI;
    public GameObject pauseUI;

    public GameObject deadUI;

    [Header("Book UI - Left Page")]
    public TextMeshProUGUI txtInstructions;
    public TextMeshProUGUI txtKeybinds;

    [Header("Book UI - Right Page")]
    public TextMeshProUGUI txtLevelName;
    public TextMeshProUGUI txtKeyCounter;
    public TextMeshProUGUI txtMemoryOrbCounter;

    [Header("Pause Menu Buttons")]
    public Button continueButton;
    public Button restartButton;
    public Button returnToMainButton;

    [Header("Mute Button Sprites")]
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    private Image muteButtonImage;
    private bool isMuted = false;
    private bool isPaused = false;

    void Awake()
    {
        // Hide all panels initially
        if (gameUI)
            gameUI.SetActive(true);
        if (infoUI)
            infoUI.SetActive(false);
        if (pauseUI)
            pauseUI.SetActive(false);
        if (deadUI)
            deadUI.SetActive(false);

        // Get the mute button's image component
        if (muteButton != null)
            muteButtonImage = muteButton.GetComponent<Image>();

        // Setup button listeners
        SetupButtonListeners();
    }

    void SetupButtonListeners()
    {
        if (pauseButton)
            pauseButton.onClick.AddListener(OnPauseButtonClicked);
        if (muteButton)
            muteButton.onClick.AddListener(OnMuteButtonClicked);
        if (bookButton)
            bookButton.onClick.AddListener(OnBookButtonClicked);
        if (continueButton)
            continueButton.onClick.AddListener(OnContinueButtonClicked);
        if (restartButton)
            restartButton.onClick.AddListener(OnRestartButtonClicked);
        if (returnToMainButton)
            returnToMainButton.onClick.AddListener(OnReturnToMainButtonClicked);
    }

    public void OnEnableUI()
    {
        if (gameUI)
            gameUI.SetActive(true);
        if (infoUI)
            infoUI.SetActive(false);
        if (pauseUI)
            pauseUI.SetActive(false);
        if (deadUI)
            deadUI.SetActive(false);
    }

    public void OnDeadUI()
    {
        if (gameUI)
            gameUI.SetActive(false);
        if (infoUI)
            infoUI.SetActive(false);
        if (pauseUI)
            pauseUI.SetActive(false);
        if (deadUI)
            deadUI.SetActive(true);
    }

    public void OnKeyCollected()
    {
        // set to one
        txtKeyCounter.text = "1/1"; // Placeholder - implement actual logic to update key count
    }

    public void OnKeyDropped()
    {
        // set to zero
        txtKeyCounter.text = "0/1"; // Placeholder - implement actual logic to update key count
    }

    // === BUTTON HANDLERS ===

    void OnPauseButtonClicked()
    {
        TogglePause();
    }

    void OnMuteButtonClicked()
    {
        ToggleMute();
    }

    void OnBookButtonClicked()
    {
        ShowBookUI();
    }

    void OnContinueButtonClicked()
    {
        TogglePause(); // Unpause the game
    }

    void OnRestartButtonClicked()
    {
        // Implement restart logic - you'll need to add this
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }

    void OnReturnToMainButtonClicked()
    {
        // Implement return to main menu - change "MainMenu" to your actual scene name
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }

    // === PAUSE FUNCTIONALITY ===

    void TogglePause()
    {
        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            if (pauseUI)
                pauseUI.SetActive(true);
            if (gameUI)
                gameUI.SetActive(false);
        }
        else
        {
            Time.timeScale = 1f;
            if (pauseUI)
                pauseUI.SetActive(false);
            if (gameUI)
                gameUI.SetActive(true);
        }
    }

    // === MUTE FUNCTIONALITY ===

    void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.volume = isMuted ? 0f : 1f;

        // Swap sprite
        if (muteButtonImage != null)
        {
            muteButtonImage.sprite = isMuted ? soundOffSprite : soundOnSprite;
        }
    }

    // === BOOK UI ===

    void ShowBookUI()
    {
        if (infoUI)
        {
            bool isActive = infoUI.activeSelf;
            infoUI.SetActive(!isActive);

            // Optionally pause when book is open
            if (!isActive)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }

    public void UpdateBookInfo(
        string levelName,
        int keysCollected,
        int totalKeys,
        int orbsCollected,
        int totalOrbs
    )
    {
        if (txtLevelName)
            txtLevelName.text = levelName;
        if (txtKeyCounter)
            txtKeyCounter.text = $"{keysCollected}/{totalKeys}";
        if (txtMemoryOrbCounter)
            txtMemoryOrbCounter.text = $"{orbsCollected}/{totalOrbs}";
    }

    public void SetBookInstructions(string instructions, string keybinds)
    {
        if (txtInstructions)
            txtInstructions.text = instructions;
        if (txtKeybinds)
            txtKeybinds.text = keybinds;
    }

    // === HUD COUNTER UPDATES ===

    public void UpdateKeyCounter(int collected, int total)
    {
        if (keyCounterText)
            keyCounterText.text = $"{collected}/{total}";
    }

    public void UpdateMemoryOrbCounter(int collected, int total)
    {
        if (memoryOrbCounterText)
            memoryOrbCounterText.text = $"{collected}/{total}";
    }
}
