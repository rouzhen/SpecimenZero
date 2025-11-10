using UnityEngine;

public class DarkFog : MonoBehaviour
{
    // allow Void to enter but not Echo

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Void"))
        {
            Physics2D.IgnoreCollision(other.collider, GetComponent<Collider2D>(), true);
        }
    }
}
