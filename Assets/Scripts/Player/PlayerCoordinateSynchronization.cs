using UnityEngine;

public class PlayerCoordinateSynchronization : MonoBehaviour
{
    public PlayerStatus ps;
    void Update()
    {
        transform.position = ps.position;
    }
}
