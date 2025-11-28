using UnityEngine;
using System.Collections;

public class HeatPlatform : MonoBehaviour
{
    [Header("Timing")]
    [SerializeField] private float crumbleDelay = 0.8f;
    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float blinkDuration = 0.3f;

    [Header("Effects")]
    [SerializeField] private float shakeIntensity = 0.05f;
    [SerializeField] private float blinkSpeed = 15f;

    private bool hasFallen = false;

    private SpriteRenderer sr;
    private Collider2D tileCollider;

    [SerializeField] private Transform visual;
    private Vector3 visualOriginalPos;

    private void Start()
    {
        sr = visual.GetComponent<SpriteRenderer>();
        tileCollider = GetComponent<Collider2D>();

        visualOriginalPos = visual.localPosition;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Echo") && !hasFallen)
        {
            StartCoroutine(CrumbleSequence());
        }
    }

    private IEnumerator CrumbleSequence()
    {
        // Touch → Countdown
        yield return new WaitForSeconds(crumbleDelay);

        hasFallen = true;

        // SHAKE (visual only)
        float shakeTimer = 0f;
        while (shakeTimer < shakeDuration)
        {
            shakeTimer += Time.deltaTime;
            Vector2 offset = Random.insideUnitCircle * shakeIntensity;

            visual.localPosition = visualOriginalPos + (Vector3)offset;

            yield return null;
        }

        visual.localPosition = visualOriginalPos;

        // BLINK
        float blinkTimer = 0f;
        while (blinkTimer < blinkDuration)
        {
            blinkTimer += Time.deltaTime;
            sr.enabled = Mathf.Sin(Time.time * blinkSpeed) > 0;
            yield return null;
        }

        sr.enabled = true;

        // DISAPPEAR
        sr.enabled = false;
        tileCollider.enabled = false;
    }
}
