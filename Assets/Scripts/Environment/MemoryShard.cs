using UnityEngine;

public class MemoryShard : MonoBehaviour
{
    public GameObject darkFog;
    public PlayerStatus playerStatus;
    public GameConstants gameConstants;
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.collider.CompareTag("Void"))
        {
            // Corutine Start
            gameConstants.onMemoryTouched.Raise(); // -> EnvironmentSounds.PlayMemoryTouchedSFX()
            playerStatus.MemoryCollection++;       // -> Also, add 1 to playerStatus.MemoryCollection
            gameConstants.onFogOff.Raise();
            if (darkFog.activeSelf) darkFog.GetComponent<DarkFog>().VanishFog();
        }
    }

    // Corutine:
    // deactivate Collision only
    // then play animation (disappearing)
    // then deactivate self
}
