using System.Collections;
using UnityEngine;

public class DarkFog : MonoBehaviour
{
    public PlayerStatus playerStatus;
    public GameConstants gameConstants;

    // allow Void to enter but not Echo

    void OnCollisionEnter2D(Collision2D other)
    {
        // forces Echo out of fog
        if (other.collider.CompareTag("Void"))
        {
            Physics2D.IgnoreCollision(other.collider, GetComponent<Collider2D>(), true);
            // dont allow player to swtich back to Echo
        }
        if (other.collider.CompareTag("Echo"))
        {
            gameConstants.onForceSwap.Raise();
        }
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
