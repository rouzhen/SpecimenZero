using UnityEngine;

public class PlayerInvokeEvents : MonoBehaviour
{
    public GameConstants gameConstants;
    public void InvokeEnableDeadUI()
    {
        // gameConstants.onEnableDeadUI.Raise();
        gameConstants.onGameRestart.Raise();
    }

    public void InvokeRestartGame()
    {
        gameConstants.onGameRestart.Raise();
    }
}
