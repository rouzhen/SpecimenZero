using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class Moving_Platform : MonoBehaviour
{
    [Header("Endpoints (editable X/Y)")]
    public Vector2 pointA = Vector2.zero; // start position (editable)
    public Vector2 pointB = new Vector2(2f, 0f); // end position (editable)

    [Header("Movement")]
    public float speed = 2f; // units per second
    public bool pingPong = true; // move back and forth if true, else stop at B
    public bool startAtB = false;
    public float waitAtEndpoints = 0.5f; // pause time at endpoints before moving back

    Rigidbody2D rb;
    Vector2 target;
    bool waiting = false;
    float waitTimer = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;

        // ensure there is a non-trigger BoxCollider2D so players can collide/ride
        var col = GetComponent<BoxCollider2D>();
        if (col == null)
            col = gameObject.AddComponent<BoxCollider2D>();
        col.isTrigger = false;

        // initialize position to pointA (or pointB if requested)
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
        if (rb == null)
            return;

        if (waiting)
        {
            waitTimer -= Time.fixedDeltaTime;
            if (waitTimer <= 0f)
            {
                waiting = false;
                // swap target after waiting
                target = (target == pointA) ? pointB : pointA;
            }
            return;
        }

        Vector2 pos = rb.position;
        // move towards target at constant speed
        Vector2 next = Vector2.MoveTowards(pos, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);

        // if reached target, either swap or stop
        if (Vector2.SqrMagnitude(next - target) < 0.0001f)
        {
            if (pingPong)
            {
                if (waitAtEndpoints > 0f)
                {
                    waiting = true;
                    waitTimer = waitAtEndpoints;
                }
                else
                {
                    target = (target == pointA) ? pointB : pointA;
                }
            }
            else
            {
                // if not pingpong and reached B, stop moving
                if (target == pointB)
                    enabled = false;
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

    void OnCollisionEnter2D(Collision2D collision)
    {
        // If something lands on top of the platform, parent it so it rides along
        foreach (var cp in collision.contacts)
        {
            if (cp.normal.y > 0.5f)
            {
                collision.transform.SetParent(transform, true);
                break;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.parent == transform)
            collision.transform.SetParent(null, true);
    }
}
