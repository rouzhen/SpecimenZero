using System;
using UnityEngine;

public class CallableButton : Caller
// One-time usage button
// Press -> Deactivated
{
    public string stateOnPressed = "Activate";

    private bool pressed = false;
    public void OnButtonPressed(string state)
    {
        pressed = true;
        Call(state);
        var am = gameObject.GetComponent<Animator>();
        am.SetTrigger("pressed");
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (pressed)
            return;

        if (!other.collider.CompareTag("Echo"))
            return;

        if (other.relativeVelocity.y > 0f)
            return;

        bool hitFromAbove = false;
        foreach (var contact in other.contacts)

        {
            // Debug.Log(contact.normal.y);
            if (contact.normal.y < -0.5f)
            {
                hitFromAbove = true;
                break;
            }
        }

        if (!hitFromAbove)
            return;

        OnButtonPressed(stateOnPressed);
    }

}