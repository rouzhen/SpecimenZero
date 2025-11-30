using UnityEngine;

public class KeyActions : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & gameConstants.playerLayer) != 0)
        {
            if (!playerStatus.voidMode)
                CollectKey();
        }

        // if (((1 << other.gameObject.layer) & gameConstants.groundLayer) != 0)
        // BounceOff();
    }

    public void CollectKey()
    {
        playerStatus.holdingKey = true;
        gameConstants.onKeyCollect.Raise();
        gameObject.SetActive(false);
    }

    public void BounceOff()
    {
        transform.position += Vector3.up * 0.1f;

        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.bodyType = RigidbodyType2D.Static;
    }
}
