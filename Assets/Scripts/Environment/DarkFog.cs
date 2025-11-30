using System.Collections;
using UnityEngine;

public class DarkFog : MonoBehaviour
{
    public PlayerStatus playerStatus;
    public GameConstants gameConstants;

    // allow Void to enter but not Echo

    void OnTriggerEnter2D(Collider2D other)
    {
        // forces Echo out of fog
        if (other.CompareTag("Void"))
        {
            Physics2D.IgnoreCollision(other, GetComponent<Collider2D>(), true);
            // dont allow player to swtich back to Echo
        }
        if (other.CompareTag("Echo"))
        {
            var rb = other.attachedRigidbody;
            if (rb == null)
                return;

            // ↓ 아래로 떨어지는 중이면 강제 스왑
            if (rb.linearVelocityY < -3f) // threshold는 상황 봐서 튜닝
            {
                gameConstants.onForceSwap.Raise();
            }
            else
            {
                // 옆에서 들어온 경우: x축으로 튕겨내기
                PushEchoSideways(other, rb);
            }
        }
    }
    void PushEchoSideways(Collider2D other, Rigidbody2D rb)
    {
        // Echo가 이 오브젝트 기준 어느 쪽에 있는지
        float dx = other.transform.position.x - transform.position.x;

        // dx > 0 이면 Echo가 오른쪽에 있음 → 더 오른쪽으로 밀어냄
        float pushDirX = Mathf.Sign(dx); // -1 또는 +1

        // 기존 y속도는 유지하고 x만 툭 치듯이 변경
        var v = rb.linearVelocity;
        v.x = pushDirX * 12f;
        rb.linearVelocity = v;
    }

    public void VanishFog()
    {
        StartCoroutine(VanishFogRoutine());
    }

    private IEnumerator VanishFogRoutine()
    {
        var fogSoundScript = GetComponent<EnvironmentSounds>();
        fogSoundScript.PlayFogVanishingSFX();

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float duration = 0.6f;
        float startAlpha = sr.color.a;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float normalized = t / duration;
            Color c = sr.color;
            c.a = Mathf.Lerp(startAlpha, 0f, normalized);
            sr.color = c;
            yield return null;
        }
        {
            Color c = sr.color;
            c.a = 0f;
            sr.color = c;
        }

        gameObject.SetActive(false);
    }

}
