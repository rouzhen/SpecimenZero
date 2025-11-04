using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatus", menuName = "Scriptable Objects/PlayerStatus")]
public class PlayerStatus : ScriptableObject
{
    [Header("Character Tracking")]
    public Vector3 position = Vector3.zero;
    [Header("Needs Reset When Restarts")]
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
