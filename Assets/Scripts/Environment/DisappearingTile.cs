using UnityEngine;
using System.Collections;

public class CrumbleBridgeTile : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float crumbleDelay = 0.8f;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float blinkDuration = 0.3f;

    [Header("Effects")]
    [SerializeField] private float shakeIntensity = 0.05f;
    [SerializeField] private float blinkSpeed = 15f;

    private bool isPlayerOnTile = false;
    private bool hasFallen = false;

    private SpriteRenderer sr;
    private Collider2D tileCollider;

    // 🔥 THIS IS THE VARIABLE YOU WERE MISSING
    private Vector3 originalPos;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        tileCollider = GetComponent<Collider2D>();

        // store starting position
        originalPos = transform.localPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Echo") && !hasFallen)
        {
            isPlayerOnTile = true;
            StartCoroutine(CrumbleSequence());
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Echo"))
        {
            isPlayerOnTile = false;
        }
    }

    private IEnumerator CrumbleSequence()
    {
        float timer = 0f;

        // Wait before crumble
        while (timer < crumbleDelay && isPlayerOnTile)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (!isPlayerOnTile)
            yield break;

        hasFallen = true;

        // -------------------- 1) SHAKE --------------------
        float shakeTimer = 0f;

        while (shakeTimer < shakeDuration)
        {
            shakeTimer += Time.deltaTime;

            Vector2 offset = Random.insideUnitCircle * shakeIntensity;

            transform.localPosition = new Vector3(
                originalPos.x + offset.x,
                originalPos.y + offset.y,
                originalPos.z
            );

            yield return null;
        }

        transform.localPosition = originalPos;

        // -------------------- 2) BLINK --------------------
        float blinkTimer = 0f;

        while (blinkTimer < blinkDuration)
        {
            blinkTimer += Time.deltaTime;
            sr.enabled = Mathf.Sin(Time.time * blinkSpeed) > 0;
            yield return null;
        }

        sr.enabled = true;

        // -------------------- 3) DISAPPEAR --------------------
        sr.enabled = false;
        tileCollider.enabled = false;

        // Optional:
        // Destroy(gameObject);
    }
}
