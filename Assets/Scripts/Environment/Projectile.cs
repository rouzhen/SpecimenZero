using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class Projectile : MonoBehaviour
{
    [Header("Endpoints (editable X/Y)")]
    public Vector2 pointA;
    public Vector2 pointB;

    [Header("Movement")]
    public float speed = 2f;
    public bool pingPong = true;
    public bool startAtB = false;
    public float waitAtEndpoints = 0.3f;

    Rigidbody2D rb;
    Vector2 target;
    bool waiting = false;
    float waitTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        var col = GetComponent<BoxCollider2D>();
        col.isTrigger = false;

        // start at A or B
        if (startAtB)
        {
            rb.position = pointB;
            target = pointA;
        }
        else
        {
            rb.position = pointA;
            target = pointB;
        }
    }

    void FixedUpdate()
    {
        if (waiting)
        {
            waitTimer -= Time.fixedDeltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                target = (target == pointA ? pointB : pointA);
            }
            return;
        }

        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);

        if ((next - target).sqrMagnitude < 0.001f)
        {
            if (pingPong)
            {
                waiting = true;
                waitTimer = waitAtEndpoints;
            }
            else
            {
                if (target == pointB)
                    enabled = false;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Projectile hit: " + collision.gameObject.name);

        // kill player if hit
        var actions = collision.gameObject.GetComponent<PlayerActions>();
        if (actions != null)
        {
            Debug.Log(" >>> Projectile killed the player");
            actions.PlayerDieAnimation();
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(pointA, 0.08f);
        Gizmos.DrawSphere(pointB, 0.08f);
        Gizmos.DrawLine(pointA, pointB);
    }
}
