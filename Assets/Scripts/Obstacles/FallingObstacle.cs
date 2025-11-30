using UnityEngine;

public class FallingObstacle : MonoBehaviour
{
    public GameConstants gameConstants;

    [Header("Pencil Settings")]
    public float fallSpeed = 5f;            // How fast the pencil falls
    public float raycastDistance = 10f;     // How far it checks for Echo below
    public LayerMask playerLayer;           // Assigned using gameConstants.playerLayer

    private Rigidbody2D rb;
    private bool hasFallen = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void Start()
    {
        // Assign player layer from scriptable object
        playerLayer = gameConstants.playerLayer;
    }

    private void Update()
    {
        if (!hasFallen)
            CheckForPlayerBelow();
    }

    private void CheckForPlayerBelow()
    {
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            raycastDistance,
            playerLayer
        );

        // If player detected below, gravity activates
        if (hit.collider != null)
        {
            StartFalling();
        }
    }

    private void StartFalling()
    {
        hasFallen = true;
        rb.bodyType = RigidbodyType2D.Dynamic;

        // Optional: force downward speed
        rb.linearVelocity = new Vector2(0, -fallSpeed);
    }

    // Pencil becomes a "trap" when touching Echo
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // If collided object is part of trapLayer, player dies the usual way
        if (((1 << collision.gameObject.layer) & gameConstants.playerLayer) != 0)
        {
            // We don't kill the player here manually.
            // PlayerActions already checks trapLayer and handles death.
            // So here we ensure the pencil stays tagged/layered correctly.
        }
    }
}
