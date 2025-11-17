using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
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

    [Header("Mute Button Sprites")]
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    private Image muteButtonImage;
    private bool isMuted = false;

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

    // === BUTTON UI FUNCTIONALITIES ===

    public void ShowPauseUI()
    {
        pauseUI.SetActive(true);
    }

    public void ClosePauseUI()
    {
        if (pauseUI)
            pauseUI.SetActive(false);
        if (gameUI)
            gameUI.SetActive(true);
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
            bool isActive = infoUI.activeSelf;
            infoUI.SetActive(!isActive);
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
