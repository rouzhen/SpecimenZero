using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Moving_Wall : MonoBehaviour
{
    public Transform startPoint;        
    public Transform endPoint;          
    public float speed = 0.2f;
    public bool autoStart = true;       // set true to begin moving immediately, false to wait
    bool closing;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (startPoint) transform.position = startPoint.position;
        closing = autoStart;            
    }
    void FixedUpdate()
    {
        if (!closing || endPoint == null) return;
        Vector2 curr = rb.position;
        Vector2 target = endPoint.position;
        Vector2 next = Vector2.MoveTowards(curr, target, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);
        // Stop moving when reached the end point
        if (Vector2.SqrMagnitude(next - target) < 0.01f) closing = false;

    }
    public void StartClosing()
    // to be referenced later if we want a condition to be set b4 wall close? eg after picking up 1st memory orb
    {
        closing = true;
    }
}