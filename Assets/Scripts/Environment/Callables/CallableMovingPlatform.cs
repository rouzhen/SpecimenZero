using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class CallableRoundTripPlatform : MonoBehaviour, ICallable
{
    [Header("Endpoints (editable X/Y)")]
    public Vector2 pointA = Vector2.zero;
    public Vector2 pointB = new Vector2(2f, 0f);

    [Header("Movement")]
    public float speed = 2f;
    public bool pingPong = true;
    public bool startAtB = false;
    public bool startWithMoving = false;
    public float waitAtEndpoints = 0.5f;

    [Header("Smoothing / Anti-boost")]
    public bool cosineEase = true;
    public float endpointDeadzone = 0.05f;
    public bool hardZeroAtFlip = true;

    [Header("Audio")]
    public AudioSource audioSource; // assign an AudioSource on this platform
    public SoundSources soundSources; // assign your SoundSources asset
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public bool sfx2D = true; // set false for 3D spatial sound

    private Rigidbody2D rb;

    private bool isMoving = false;
    private Vector2 lastPosition;
    private Vector2 delta;

    private readonly List<Rigidbody2D> riders = new List<Rigidbody2D>();

    // easing-based motion state
    private Vector2 a, b;
    private float t01 = 0f;   // 0..1 progress A->B
    private int dir = 1;      // +1 forward, -1 backward
    private bool waiting = false;
    private float waitTimer = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        isMoving = startWithMoving;

        // Audio init
        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = true;
            audioSource.spatialBlend = sfx2D ? 0f : 1f;
            audioSource.volume = sfxVolume;
        }
        if (audioSource != null && soundSources != null && soundSources.MovingPlatform != null)
        {
            audioSource.clip = soundSources.MovingPlatform;
        }
    }

    private void Start()
    {
        a = pointA;
        b = pointB;

        if (startAtB)
        {
            rb.position = b;
            t01 = 1f;
            dir = -1;
        }
        else
        {
            rb.position = a;
            t01 = 0f;
            dir = 1;
        }

        lastPosition = rb.position;
    }

    private void FixedUpdate()
    {
        Vector2 beforePos = rb.position;

        if (isMoving)
        {
            if (waiting)
            {
                waitTimer -= Time.fixedDeltaTime;
                if (waitTimer <= 0f) waiting = false;
            }
            else
            {
                float dist = Vector2.Distance(a, b);
                if (dist > 0.0001f)
                {
                    float stepLinear = (speed / dist) * Time.fixedDeltaTime * dir;
                    float tNext = Mathf.Clamp01(t01 + stepLinear);

                    float Ease(float t) => cosineEase ? 0.5f - 0.5f * Mathf.Cos(Mathf.PI * t) : t;

                    Vector2 nextPos = Vector2.Lerp(a, b, Ease(tNext));
                    rb.MovePosition(nextPos);

                    bool hitEnd = (tNext <= 0f) || (tNext >= 1f);
                    if (hitEnd)
                    {
                        if (pingPong)
                        {
                            rb.MovePosition((tNext <= 0f) ? a : b);

                            if (waitAtEndpoints > 0f)
                            {
                                waiting = true;
                                waitTimer = waitAtEndpoints;
                            }

                            dir *= -1;

                            if (hardZeroAtFlip)
                            {
                                delta = Vector2.zero;
                                lastPosition = rb.position;
                            }
                        }
                        else
                        {
                            // stop at B in one-way mode
                            if (tNext >= 1f) isMoving = false;
                        }
                    }

                    t01 = tNext;
                }
            }
        }

        delta = rb.position - lastPosition;

        // apply carry to riders (keep rider system)
        Vector2 carry = delta;

        // endpoint deadzone: suppress carry near endpoints
        bool nearEnd =
            (Vector2.Distance(rb.position, a) <= endpointDeadzone) ||
            (Vector2.Distance(rb.position, b) <= endpointDeadzone);
        if (nearEnd) carry = Vector2.zero;

        if (riders.Count > 0 && carry != Vector2.zero)
        {
            for (int i = riders.Count - 1; i >= 0; i--)
            {
                var r = riders[i];
                if (r == null) { riders.RemoveAt(i); continue; }
                r.position += carry; // keep original rider move logic
            }
        }

        lastPosition = rb.position;

        if (audioSource != null && audioSource.clip != null)
        {
            // We only play if:
            // 1. The script says we are in 'Moving' mode
            // 2. We are not currently waiting at an endpoint
            // 3. We physically moved this frame (delta > 0)
            bool actuallyMoving = isMoving && !waiting && (delta.sqrMagnitude > 0.00001f);

            if (actuallyMoving)
            {
                if (!audioSource.isPlaying) audioSource.Play();
            }
            else
            {
                if (audioSource.isPlaying) audioSource.Pause();
            }
        }
    }

    // ----- ICallable -----
    public void OnCalled(string state)
    {
        if (state == "Activate")
        {
            isMoving = true;
            lastPosition = rb.position;
        }
        else if (state == "Deactivate")
        {
            isMoving = false;
            lastPosition = rb.position;
        }
    }

    public void Call()
    {
        isMoving = !isMoving;
        if (!isMoving)
        {
            lastPosition = rb.position;
        }

        if (audioSource != null && audioSource.clip != null)
        {
            if (isMoving && !audioSource.isPlaying) audioSource.Play();
            else if (!isMoving && audioSource.isPlaying) audioSource.Pause();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(pointA, 0.08f);
        Gizmos.DrawSphere(pointB, 0.08f);
        Gizmos.DrawLine(pointA, pointB);
    }

    // ----- Rider Handling -----
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.rigidbody != null && !riders.Contains(collision.rigidbody))
        {
            riders.Add(collision.rigidbody);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.rigidbody != null)
        {
            riders.Remove(collision.rigidbody);
        }
    }
}