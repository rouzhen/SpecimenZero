using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class CallableVerticalMovingPlatform : MonoBehaviour, ICallable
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

    public Vector2 Delta { get; private set; }
    public Vector2 CurrentVelocity { get; private set; }
    public bool IsNearEndpoint { get; private set; }

    [Header("Audio")]
    public AudioSource audioSource; // assign an AudioSource on this platform
    public SoundSources soundSources; // assign your SoundSources asset
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public bool sfx2D = true; // set false for 3D spatial sound

    private Rigidbody2D rb;
    private Vector2 a, b;
    private float t01 = 0f;
    private int dir = 1;
    private bool waiting = false;
    private float waitTimer = 0f;
    private Vector2 lastPos;

    // 시작 시 이동 여부는 startWithMoving으로 결정
    private bool isMoving = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = false;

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

        lastPos = rb.position;

        // 여기서 시작 상태 반영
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

    void FixedUpdate()
    {
        Vector2 before = rb.position;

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
                    float linearStep = (speed / dist) * Time.fixedDeltaTime * dir;
                    float tNext = Mathf.Clamp01(t01 + linearStep);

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
                                Delta = Vector2.zero;
                                CurrentVelocity = Vector2.zero;
                                lastPos = rb.position;
                            }
                        }
                        else
                        {
                            enabled = false;
                        }
                    }

                    t01 = tNext;
                }
            }
        }

        Delta = rb.position - lastPos;
        CurrentVelocity = (Time.fixedDeltaTime > 0f) ? (Delta / Time.fixedDeltaTime) : Vector2.zero;

        IsNearEndpoint =
            (Vector2.Distance(rb.position, a) <= endpointDeadzone) ||
            (Vector2.Distance(rb.position, b) <= endpointDeadzone);

        if (IsNearEndpoint)
        {
            CurrentVelocity = Vector2.zero;
        }

        lastPos = rb.position;

        // --- Audio play/pause ---
        if (audioSource != null && audioSource.clip != null)
        {
            bool actuallyMoving = isMoving && !waiting && (CurrentVelocity.sqrMagnitude > 0.00001f);
            if (actuallyMoving)
            {
                if (!audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
            else
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Pause();
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(pointA, 0.08f);
        Gizmos.DrawSphere(pointB, 0.08f);
        Gizmos.DrawLine(pointA, pointB);
    }

    // ----- Activate/Deactivate -----
    public void OnCalled(string state)
    {
        if (state == "Activate")
        {
            isMoving = true;
            waiting = false;
            lastPos = rb.position;
            // resume audio if clip is set
            if (audioSource != null && audioSource.clip != null && !audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else if (state == "Deactivate")
        {
            isMoving = false;
            waiting = false;
            Delta = Vector2.zero;
            CurrentVelocity = Vector2.zero;
            lastPos = rb.position;
            // pause audio on deactivate
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Pause();
            }
        }
    }

    public void Call()
    {
        isMoving = !isMoving;
        waiting = false;
        Delta = Vector2.zero;
        CurrentVelocity = Vector2.zero;
        lastPos = rb.position;
        // toggle audio accordingly
        if (audioSource != null && audioSource.clip != null)
        {
            if (isMoving)
            {
                if (!audioSource.isPlaying) audioSource.Play();
            }
            else
            {
                if (audioSource.isPlaying) audioSource.Pause();
            }
        }
    }
}
