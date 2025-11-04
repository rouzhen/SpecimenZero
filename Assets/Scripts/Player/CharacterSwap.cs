using System.Collections;
using UnityEngine;

public class CharacterSwap : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    private GameObject echo;
    private GameObject vvoid;

    void Awake()
    {
        echo = transform.Find("Echo")?.gameObject;
        vvoid = transform.Find("Void")?.gameObject;

        if (echo == null || vvoid == null)
        {
            Debug.LogError("Echo or Void child not found under PlayerManager!");
            return;
        }

        // Init Status
        playerStatus.voidMode = false;
        echo.SetActive(!playerStatus.voidMode);
        vvoid.SetActive(playerStatus.voidMode);
    }

    public void Swap()
    {
        StartCoroutine(SwapCoroutine());
    }

    private IEnumerator SwapCoroutine()
    {
        playerStatus.voidMode = !playerStatus.voidMode;

        var activePlayer = playerStatus.voidMode ? echo : vvoid;
        var nextPlayer = playerStatus.voidMode ? vvoid : echo;

        // 스왑
        activePlayer.SetActive(false);
        yield return null;
        nextPlayer.transform.position = playerStatus.position;
        nextPlayer.SetActive(true);
    }
}