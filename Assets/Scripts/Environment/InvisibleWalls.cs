using UnityEngine;

public class InvisibleWalls : MonoBehaviour
{
    public GameConstants gameConstants;

    private BoxCollider2D boxCollider;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            gameConstants.onGameRestart.Raise();
        }
    }
}
