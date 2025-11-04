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
            PlayerDieAnimation();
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
        Debug.Log("씨발이거실행은된거냐?");
        var rb = gameObject.GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;

        var playerMovement = gameObject.GetComponent<PlayerMovement>();
        if (playerMovement != null)
            playerMovement.disableMove = true;

        var voidMovement = gameObject.GetComponent<VoidMovement>();
        if (voidMovement != null)
            voidMovement.disableMove = true;
    }
}
