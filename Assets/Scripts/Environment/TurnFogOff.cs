using UnityEngine;

public class TurnFogOff : MonoBehaviour
{
    public GameObject darkFog;
    public GameConstants gameConstants;

    // allow Void to enter but not Echo

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Void"))
        {
            gameConstants.onButtonPushed.Raise();
            gameConstants.onFogOff.Raise();
            if (darkFog.activeSelf) darkFog.GetComponent<DarkFog>().VanishFog();
        }
    }
}
