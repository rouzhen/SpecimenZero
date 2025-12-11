using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerActions : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & gameConstants.trapLayer) != 0)
        {
            if (!playerStatus.voidMode)
            {
                PlayerDieAnimation();

            }
        }
    }
    public void PlayerDieAnimation()
    {
        DisableInput();

        var animator = gameObject.GetComponentInChildren<Animator>();
        if (animator != null)
            animator.SetTrigger("die");
    }

    public void DisableInput()
    {
        var rb = gameObject.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero;
        // rb.bodyType = RigidbodyType2D.Static;

        playerStatus.disableInput = true;
    }
}
