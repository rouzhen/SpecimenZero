using UnityEngine;

public class TurnFogOff : MonoBehaviour
{
    public GameObject darkFog;

    // allow Void to enter but not Echo

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Echo"))
        {
            darkFog.SetActive(false);
        }
    }
}
