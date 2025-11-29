using UnityEngine;

public class CallerLever : Caller
{
    public string leftState = "Activate";
    public string rightState = "Deactivate";

    private bool isLeft = false;
    private Animator am;

    protected override void Awake()
    {
        base.Awake();
        am = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.collider.CompareTag("Echo"))
            return;

        ToggleLever();
    }

    private void ToggleLever()
    {
        if (!isLeft)
        {
            isLeft = true;
            am.SetTrigger("left");
            Call(leftState);
        }
        else
        {
            isLeft = false;
            am.SetTrigger("right");
            Call(rightState);
        }
    }
}
