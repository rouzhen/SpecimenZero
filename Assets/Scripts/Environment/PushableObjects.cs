using UnityEngine;

// uncomment all the else if IF we want to allow void to pass through pushable objects

public class PushableObjects : MonoBehaviour
{
    public Animator playerAnimator;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Echo"))
        {
            playerAnimator.SetBool("isPushing", true);
        }
        // else if (collision.collider.CompareTag("Void"))
        // {
        //     playerAnimator.SetBool("isPushing", false);
        //     Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>(), true);
        // }
    }

    // Called every physics frame while collision persists:
    void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Echo"))
        {
            playerAnimator.SetBool("isPushing", true);
        }
        // else if (collision.collider.CompareTag("Void"))
        // {
        //     playerAnimator.SetBool("isPushing", false);
        //     Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>(), true);
        // }
    }

    // Called when the collision stops:
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Echo"))
        {
            playerAnimator.SetBool("isPushing", false);
        }
        // else if (collision.collider.CompareTag("Void"))
        // {
        //     playerAnimator.SetBool("isPushing", false);
        //     Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>(), true);
        // }
    }
}
