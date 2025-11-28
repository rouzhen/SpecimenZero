using System;
using UnityEngine;

public class CallableButton : Caller
// One-time usage button
// Press -> Deactivated
{
    public void OnButtonPressed(string state)
    {
        Call(state);
        var am = gameObject.GetComponent<Animator>();
        am.SetTrigger("pressed");
        var cd = gameObject.GetComponent<Collider2D>();
        cd.enabled = false;
    }

}