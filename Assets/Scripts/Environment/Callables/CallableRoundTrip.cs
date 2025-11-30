using UnityEngine;

public class CallableRoundTrip : MonoBehaviour, ICallable
{
    public Vector2 initialPos;
    public Vector2 targetPos;
    public bool startWithMoving = true;
    public bool resetPosWhenDeactivated = true;
    public float speed = 5f;

    private bool isMoving = false;
    private bool direction = true; // true: initial -> target, false: target -> initial
    private Coroutine crt;

    private void Start()
    {
        transform.position = initialPos; // 먼저 위치 세팅
        if (startWithMoving) { crt = StartCoroutine(RoundTrip()); }
    }

    public void OnCalled(string state)
    {
        if (state == "Activate")
        {
            if (!isMoving)
            {
                crt = StartCoroutine(RoundTrip());
            }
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

        if (resetPosWhenDeactivated)
        {
            transform.position = initialPos;
            direction = true; // 다음에 다시 시작하면 initial -> target
        }
    }

    private System.Collections.IEnumerator RoundTrip()
    {
        isMoving = true;

        while (isMoving)
        {
            Vector2 to = direction ? targetPos : initialPos;
            while (isMoving && Vector2.Distance(transform.position, to) > 0.01f)
            {
                transform.position = Vector2.MoveTowards(
                    transform.position,
                    to,
                    speed * Time.deltaTime
                );
                yield return null;
            }

            if (!isMoving) break;

            transform.position = to;
            direction = !direction;

            yield return null;
        }

        crt = null;
        isMoving = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(initialPos, 0.08f);
        Gizmos.DrawSphere(targetPos, 0.08f);
        Gizmos.DrawLine(initialPos, targetPos);
    }
}
