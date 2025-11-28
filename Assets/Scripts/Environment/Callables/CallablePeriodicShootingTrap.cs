using UnityEngine;

public class CallablePeriodicShootingTrap : MonoBehaviour, ICallable
{
    public Vector2 initialPos;
    public Vector2 targetPos;
    public float speed = 5f;
    public float cycle = 2f;
    public bool startWithMoving = true;

    private bool isMoving = false;
    private Coroutine crt;

    private SpriteRenderer sr;
    private Collider2D col;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        if (startWithMoving) { crt = StartCoroutine(MoveToTargetLoop()); }
    }

    private void Start()
    {
        transform.position = initialPos;
    }

    public void OnCalled(string state)
    {
        if (state == "Activate")
        {
            if (!isMoving)
                crt = StartCoroutine(MoveToTargetLoop());
        }
        else if (state == "Deactivate")
        {
            Deactivate();
        }
    }

    private void Deactivate()
    {
        if (crt != null)
        {
            StopCoroutine(crt);
            crt = null;
        }

        isMoving = false;
        SetTrapVisible(false);
        transform.position = initialPos;
    }

    private void SetTrapVisible(bool visible)
    {
        if (sr != null) sr.enabled = visible;
        if (col != null) col.enabled = visible;
    }

    private System.Collections.IEnumerator MoveToTargetLoop()
    {
        isMoving = true;

        while (isMoving)
        {
            transform.position = initialPos;
            SetTrapVisible(true);

            while (isMoving && Vector2.Distance(transform.position, targetPos) > 0.01f)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    targetPos,
                    speed * Time.deltaTime
                );

                yield return null;
            }

            if (!isMoving)
                break;

            SetTrapVisible(false);

            yield return new WaitForSeconds(cycle);
        }

        isMoving = false;
        crt = null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(initialPos, 0.08f);
        Gizmos.DrawSphere(targetPos, 0.08f);
        Gizmos.DrawLine(initialPos, targetPos);
    }
}
