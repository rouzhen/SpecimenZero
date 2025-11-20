using UnityEngine;

public class DarkFog : MonoBehaviour
{
    public PlayerStatus playerStatus;

    // allow Void to enter but not Echo

    void OnCollisionEnter2D(Collision2D other)
    {
        // forces Echo out of fog
        if (other.collider.CompareTag("Void"))
        {
            Physics2D.IgnoreCollision(other.collider, GetComponent<Collider2D>(), true);
            // dont allow player to swtich back to Echo
        }
    }
}
