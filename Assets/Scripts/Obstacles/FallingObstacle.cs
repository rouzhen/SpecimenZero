using UnityEngine;

public class FallingObstacle : MonoBehaviour
{
    public GameConstants gameConstants;
    [Header("Audio")]
    public AudioSource audioSource; // assign an AudioSource on this platform
    public SoundSources soundSources; // assign your SoundSources asset
    [Range(0f, 1f)] public float sfxVolume = 1f;
    public bool sfx2D = true; // set false for 3D spatial sound

    [Header("Pencil Settings")]
    public float fallSpeed = 5f;
    public float raycastDistance = 10f;
    public LayerMask playerLayer;

    private Rigidbody2D rb;
    private bool hasFallen = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        if (audioSource != null)
        {
            audioSource.playOnAwake = false;
            audioSource.loop = false;
            audioSource.spatialBlend = sfx2D ? 0f : 1f;
            audioSource.volume = sfxVolume;
        }
        if (audioSource != null && soundSources != null && soundSources.SpikeTrapFalling != null)
        {
            audioSource.clip = soundSources.SpikeTrapFalling;
        }
    }

    void Start()
    {
        playerLayer = gameConstants.playerLayer;
    }

    void Update()
    {
        if (!hasFallen) CheckForPlayerBelow();
    }

    void CheckForPlayerBelow()
    {
        var hit = Physics2D.Raycast(transform.position, Vector2.down, raycastDistance, playerLayer);
        if (hit.collider != null) StartFalling();
    }

    void StartFalling()
    {
        hasFallen = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearVelocity = new Vector2(0f, -fallSpeed);

        if (soundSources != null)
        {
            audioSource.Play();
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & gameConstants.playerLayer) != 0)
        {
            // Player death is handled elsewhere; no-op.
        }
    }

    // --- Gizmos ---
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 from = transform.position;
        Vector3 to = from + Vector3.down * raycastDistance;

        Gizmos.DrawLine(from, to);
        Gizmos.DrawWireSphere(from, 0.07f);
        Gizmos.DrawWireSphere(to, 0.07f);
    }
}
