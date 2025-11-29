using UnityEngine;

public class CallableShootingTrap : MonoBehaviour, ICallable
{
    public Vector2 initialPos;
    public Vector2 targetPos;
    public float speed = 5f;

    private bool isMoving = false;
    private Coroutine crt;

    private void Start()
    {
        transform.position = initialPos;
    }

    public void OnCalled(string state)
    {
        if (state == "Activate")
        {
            if (!isMoving)
                crt = StartCoroutine(MoveToTarget());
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
    }

    private System.Collections.IEnumerator MoveToTarget()
    {
        isMoving = true;

        while (isMoving && Vector2.Distance(transform.position, targetPos) > 0.01f)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );

            yield return null;
        }

        isMoving = false;
        crt = null;
    }
}
