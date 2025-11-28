using UnityEngine;

public class CallerLever : Caller
{
    public string downState = "Activate";
    public string upState = "Deactivate";

    private bool isDown = false;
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
        if (!isDown)
        {
            isDown = true;
            am.SetTrigger("down");
            Call(downState);
        }
        else
        {
            isDown = false;
            am.SetTrigger("up");
            Call(upState);
        }
    }
}
