using UnityEngine;

public class PushableObjects : MonoBehaviour
{
    public Animator playerAnimator;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerAnimator.SetBool("isPushing", true);
        }
    }

    // Called every physics frame while collision persists:
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerAnimator.SetBool("isPushing", true);
        }
    }

    // Called when the collision stops:
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            playerAnimator.SetBool("isPushing", false);
        }
    }
}
