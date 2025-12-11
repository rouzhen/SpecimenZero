using System;
using UnityEngine;

public class Corruption : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;
    [NonSerialized] public float heatCorruptionAccel = 1;

    void FixedUpdate()
    {
        if (playerStatus.Corruption > 1)
        {
            gameConstants.onPlayerDie.Raise();
            // gameConstants.onGameRestart.Raise();
            return;
        }
        playerStatus.Corruption += heatCorruptionAccel * Time.fixedDeltaTime * (1f / gameConstants.MaxCorruptionTime);
        gameConstants.onCorrupt.Raise(playerStatus.Corruption);
    }
}
