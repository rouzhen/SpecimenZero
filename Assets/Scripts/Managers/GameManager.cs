using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    public void OnRestartGame()
    {
        // THIS FUNCTION SHOULD BE ONLY INVOKED BY EVENTLISTNER
        // PLS DON'T CALL THIS FUNCTION VIA INSPECTOR OR CODE

        // Reset player status
        playerStatus.voidMode = false;
        playerStatus.holdingKey = false;
        playerStatus.Corruption = 0f;
        playerStatus.disableInput = false;

        // Reset Timescale
        Time.timeScale = 1f;

        // Scene Reload
        var currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public string nextSceneName;

    public void onChangeScene()
    {
        SceneManager.LoadScene(nextSceneName);
        return;
    }
}
