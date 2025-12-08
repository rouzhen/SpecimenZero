using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Player Status")]
    public PlayerStatus playerStatus;

    [Header("HUD Counters")]
    public TextMeshProUGUI keyCounterText;
    public TextMeshProUGUI memoryOrbCounterText;

    [Header("Main Menu Panels")]
    public GameObject mainMenuUI;
    public GameObject instructionsUI;
    public GameObject optionsUI;

    [Header("In Game Panels")]
    public GameObject gameUI;
    public GameObject infoUI;
    public GameObject pauseUI;
    public GameObject deadUI;
    public GameObject inGameOptionsUI;

    [Header("Book UI - Left Page")]
    public TextMeshProUGUI txtInstructions;
    public TextMeshProUGUI txtKeybinds;

    [Header("Book UI - Right Page")]
    public TextMeshProUGUI txtLevelName;
    public TextMeshProUGUI txtKeyCounter;
    public TextMeshProUGUI txtMemoryOrbCounter;

    [Header("Mute Button Sprites")]
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;
    public Image muteButtonImage;

    [Header("Pause Button Sprites")]
    public Sprite pausedSprite;
    public Sprite toPauseSprite;
    public Image pauseButtonImage;
    private bool isMuted = false;

    void Awake()
    {
        // Hide all panels initially except main menu
        if (gameUI)
            gameUI.SetActive(true);
        if (infoUI)
            infoUI.SetActive(false);
        if (pauseUI)
            pauseUI.SetActive(false);
        if (deadUI)
            deadUI.SetActive(false);
        if (mainMenuUI)
            mainMenuUI.SetActive(true);
        if (instructionsUI)
            instructionsUI.SetActive(false);
        if (optionsUI)
            optionsUI.SetActive(false);
        if (inGameOptionsUI)
            inGameOptionsUI.SetActive(false);

        isMuted = false;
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
            deadUI.SetActive(false);

        if (isMuted)
            muteButtonImage.sprite = soundOffSprite;
        else
            muteButtonImage.sprite = soundOnSprite;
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

    // === BUTTON UI FUNCTIONALITIES ===

    public void ShowPauseUI()
    {
        playerStatus.disableInput = true;
        pauseUI.SetActive(true);
        pauseButtonImage.sprite = pausedSprite;
    }

    public void ClosePauseUI()
    {
        playerStatus.disableInput = false;
        if (inGameOptionsUI)
            inGameOptionsUI.SetActive(false);

        if (pauseUI)
            pauseUI.SetActive(false);
        if (gameUI)
            gameUI.SetActive(true);
        pauseButtonImage.sprite = toPauseSprite;
    }

    // === MUTE FUNCTIONALITY ===

    public void ChangeMuteIcon()
    {
        if (muteButtonImage != null)
        {
            isMuted = !isMuted;
            if (isMuted)
            {
                muteButtonImage.sprite = soundOffSprite;
            }
            else
            {
                muteButtonImage.sprite = soundOnSprite;
            }
        }
    }

    // === BOOK UI ===

    public void ShowBookUI()
    {
        if (infoUI)
        {
            playerStatus.disableInput = true;
            infoUI.SetActive(true);
        }
    }

    public void HideBookUI()
    {
        if (infoUI)
        {
            playerStatus.disableInput = false;
            infoUI.SetActive(false);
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

    // === MAIN MENU ===

    public void ShowMainMenuInstructions()
    {
        if (mainMenuUI)
            mainMenuUI.SetActive(false);

        if (optionsUI)
            optionsUI.SetActive(false);
        if (instructionsUI)
            instructionsUI.SetActive(true);
    }

    public void ShowMainMenuOptions()
    {
        if (mainMenuUI)
            mainMenuUI.SetActive(false);
        if (instructionsUI)
            instructionsUI.SetActive(false);
        if (optionsUI)
            optionsUI.SetActive(true);
    }

    // I have this instead of just reusing GameManager's ReturnToMainMenu()
    // because if we just load a new scene, the button press sound wont be heard
    // THIS CHECKS FOR OnMainMenuReturn event
    // DO NOT CONFUSE IT WITH OnReturnToMainMenu event
    public void ShowMainMenu()
    {
        if (instructionsUI)
            instructionsUI.SetActive(false);
        if (optionsUI)
            optionsUI.SetActive(false);
        if (mainMenuUI)
            mainMenuUI.SetActive(true);
    }

    public void ShowInGameOption()
    {
        inGameOptionsUI.SetActive(true);
        pauseUI.SetActive(false);
    }

    public void ShowLevelSelect()
    {
        Time.timeScale = 1f;
        playerStatus.disableInput = false;
        UnityEngine.SceneManagement.SceneManager.LoadScene("LevelSelect");
    }
}
