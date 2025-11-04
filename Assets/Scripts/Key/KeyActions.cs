using UnityEngine;

public class KeyActions : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    public void OnTriggerEnter2D(Collider2D other)
    {
        //gameConstants.playerLayer에 걸렸으면...
        if (!playerStatus.voidMode) CollectKey();

        //gameConstants.groundLayer에 걸렸으면...
        // BounceOff
    }
    public void CollectKey()
    {
        playerStatus.holdingKey = true;
        gameObject.SetActive(false);
    }

    public void BounceOff()
    {
        // 현재 위치에서 0.1 unit 위로 움직이고
        // bodyType Static으로 변경
    }
}
