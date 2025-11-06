using UnityEngine;

public class Scene_change : MonoBehaviour
{
    public SimpleGameEvent onExit;

    public string playerTag = "Player";

    void OnTriggerEnter2D(Collider2D other)
    {
        if (onExit != null)
        {
            onExit.Raise();
        }
    }
}
