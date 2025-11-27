using Unity.Mathematics;
using UnityEngine;

public class Wind : MonoBehaviour
{
    public GameConstants gameConstants;

    [Header("Wind Settings")]
    public Vector2 windDirection = Vector2.right; // 바람 방향
    public float windPowerToEcho = 5f;
    public float windPowerToVoid = 10f;
    public float antiGravity = 9.82f;

    private void OnTriggerStay2D(Collider2D other)
    {
        int otherMask = 1 << other.gameObject.layer;

        bool isEcho =
            (gameConstants.playerLayer.value & otherMask) != 0;
        bool isVoid =
            (gameConstants.voidLayer.value & otherMask) != 0;

        if (!isEcho && !isVoid) return;

        Rigidbody2D rb = other.attachedRigidbody;
        if (rb == null) return;

        // 방향은 정규화해서 쓰고, Echo/Void에 따라 세기만 다르게
        Vector2 dir = windDirection.normalized;
        float power = isEcho ? windPowerToEcho : windPowerToVoid;

        // 바람은 보통 지속적인 힘이니까 Force로
        if (rb.linearVelocityY < -5)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, 0);
        }
        rb.AddForce(dir * power, ForceMode2D.Force);
    }
}
