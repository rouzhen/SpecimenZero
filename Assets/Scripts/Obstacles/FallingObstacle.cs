using UnityEngine;

public class FallingObstacle : MonoBehaviour
{
    public GameConstants gameConstants;
    public EnvironmentSounds environmentSounds; // assign in Inspector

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

        if (environmentSounds != null)
        {
            environmentSounds.PlaySpikeTrapFallingSFX();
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
