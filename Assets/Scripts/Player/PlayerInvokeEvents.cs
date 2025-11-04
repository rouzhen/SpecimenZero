using UnityEngine;

public class PlayerInvokeEvents : MonoBehaviour
{
    public GameConstants gameConstants;
    public void InvokePlayerDie()
    {
        gameConstants.onPlayerDie.Raise();
    }

    public void InvokeRestartGame()
    {
        gameConstants.onGameRestart.Raise();
    }
}
