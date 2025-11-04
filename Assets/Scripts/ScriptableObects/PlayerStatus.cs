using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatus", menuName = "Scriptable Objects/PlayerStatus")]
public class PlayerStatus : ScriptableObject
{
    public Vector3 position = Vector3.zero;
    public bool voidMode = false;
    public float x
    {
        get { return position.x; }
    }
    public float y
    {
        get { return position.y; }
    }
}
