using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;
    // Private 
    private GameObject player;

    void Awake()
    {
        // 씬에서 "Player" 찾아서 연결
        // 실패하면
    }
    public void DisableInput()
    {
        // 죽으면 Input 막기
    }

    public void RestartGame()
    {
        // Scene Load
    }

    public void PlayerDie()
    {
        // DisableInput() 하고
        // Animation
    }


}
