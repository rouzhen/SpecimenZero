using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class CallableRoundTripPlatform : MonoBehaviour, ICallable
{
    [Header("Endpoints (world space X/Y)")]
    public Vector2 initialPos = Vector2.zero;
    public Vector2 targetPos = new Vector2(2f, 0f);

    [Header("Movement")]
    public float speed = 2f;
    public bool startAtTarget = false;
    public bool startWithMoving = false;

    private Rigidbody2D rb;

    private bool isMoving = false;
    private bool goingToTarget = true;

    private Vector2 lastPosition;
    private Vector2 delta;

    private readonly List<Rigidbody2D> riders = new List<Rigidbody2D>();

    // ----- Unity Lifecycle -----
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        isMoving = startWithMoving;
    }

    private void Start()
    {
        if (startAtTarget)
        {
            rb.position = targetPos;
            goingToTarget = false;
        }
        else
        {
            rb.position = initialPos;
            goingToTarget = true;
        }

        lastPosition = rb.position;
    }

    private void FixedUpdate()
    {
        if (isMoving)
        {
            Vector2 currentPos = rb.position;
            Vector2 target = goingToTarget ? targetPos : initialPos;

            float step = speed * Time.fixedDeltaTime;
            Vector2 newPos = Vector2.MoveTowards(currentPos, target, step);

            rb.MovePosition(newPos);

            if (Vector2.SqrMagnitude(newPos - target) < 0.0001f)
            {
                goingToTarget = !goingToTarget;
            }
        }

        delta = rb.position - lastPosition;

        if (riders.Count > 0 && delta != Vector2.zero)
        {
            for (int i = riders.Count - 1; i >= 0; i--)
            {
                var r = riders[i];
                if (r == null) { riders.RemoveAt(i); continue; }
                r.position += delta;
            }
        }

        lastPosition = rb.position;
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
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(initialPos, 0.08f);
        Gizmos.DrawSphere(targetPos, 0.08f);
        Gizmos.DrawLine(initialPos, targetPos);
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
