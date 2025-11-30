using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class ActionManager : MonoBehaviour
{
    public UnityEvent<bool> jump;
    public UnityEvent<int> move;
    public UnityEvent<Vector2> fly;
    public UnityEvent swap;
    public UnityEvent interact;


    public void OnJumpAction(InputAction.CallbackContext context)
    {
        if (context.started)
            jump.Invoke(true);
        else if (context.canceled)
            jump.Invoke(false);
    }

    public void OnMoveAction(InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
        {
            int dir = context.ReadValue<float>() > 0 ? 1 : -1;
            move.Invoke(dir);
        }
        else if (context.canceled)
        {
            move.Invoke(0);
        }
    }

    public void OnVoidMoveAction(InputAction.CallbackContext context)
    {
        if (context.started || context.performed)
        {
            Vector2 dir = context.ReadValue<Vector2>();
            fly.Invoke(dir);
        }
        else if (context.canceled)
        {
            fly.Invoke(Vector2.zero);
        }
    }

    public void OnSwap(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            swap.Invoke();
        }
    }
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            interact.Invoke();
        }
    }

}
