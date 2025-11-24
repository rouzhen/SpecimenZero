
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class PaperInteraction : MonoBehaviour
{
    public PlayerStatus playerStatus;
    public GameConstants gameConstants;
    public Sprite cg;

    private bool cgEnabled = false;
    private float cgClosableTime = 0f;
    public void OnInteract()
    {
        if (cgEnabled) return;
        gameConstants.onEnableIngameCG.Raise(cg);
        cgEnabled = true;
        playerStatus.disableInput = true;
        Time.timeScale = 0;

        cgClosableTime = Time.unscaledTime + 0.5f; // Can be disabled after 0.5sec
    }

    void Update()
    {
        if (!cgEnabled) return;
        if (Time.unscaledTime < cgClosableTime) return;

        if (Input.anyKeyDown)
        {
            Time.timeScale = 1;
            playerStatus.disableInput = false;
            gameConstants.onDisableIngameCG.Raise();
            cgEnabled = false;
        }
    }
}
