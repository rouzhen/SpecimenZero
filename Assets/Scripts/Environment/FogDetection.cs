using UnityEngine;

public class FogDetection : MonoBehaviour
{
    public PlayerStatus playerStatus; // assign in Inspector
    int fogCount = 0;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Void") && !other.CompareTag("Player") && !other.CompareTag("Echo"))
            return;
        fogCount++;
        if (fogCount == 1)
        {
            playerStatus.inFog = true;
            // Debug.Log("inFog = true");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Void") && !other.CompareTag("Player") && !other.CompareTag("Echo"))
            return;
        fogCount = Mathf.Max(0, fogCount - 1);
        if (fogCount == 0)
        {
            playerStatus.inFog = false;
            // Debug.Log("inFog = false");
        }
    }
}
