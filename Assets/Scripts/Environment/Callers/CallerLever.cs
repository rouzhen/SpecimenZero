using UnityEngine;

public class CallerLever : Caller
{
    public string leftState = "Activate";
    public string rightState = "Deactivate";

    [Header("Color Settings")]
    public Color activeColor = Color.green;
    public Color inactiveColor = Color.red; 

    public bool startWithLeft = false;

    private bool isLeft = false;
    private Animator am;
    private SpriteRenderer sr;
    
    protected override void Awake()
    {
        base.Awake();
        am = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        if (startWithLeft)
        {
            isLeft = true;
            am.SetTrigger("left");
        }
        UpdateColor();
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
        UpdateColor();
    }
    private void UpdateColor()
    {
        // If "isLeft" is your Active state, use green.
        if (isLeft)
        {
            sr.color = activeColor;
        }
        else
        {
            sr.color = inactiveColor;
        }
    }
}
