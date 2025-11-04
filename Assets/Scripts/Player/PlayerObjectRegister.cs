using UnityEngine;

public class PlayerObjectRegister : MonoBehaviour
{
    public PlayerStatus ps;
    void Awake()
    {
        ps.playerObject = gameObject;
    }
}
