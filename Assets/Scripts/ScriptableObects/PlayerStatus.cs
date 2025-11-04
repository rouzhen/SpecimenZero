using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatus", menuName = "Scriptable Objects/PlayerStatus")]
public class PlayerStatus : ScriptableObject
{
    [Header("Character Tracking")]
    public Vector3 position = Vector3.zero;
    public float x
    {
        get { return position.x; }
    }
    public float y
    {
        get { return position.y; }
    }
    
    [Header("Needs Reset When Restarts")]
    public bool voidMode = false;
    public bool holdingKey = false;

    [Header("Player Progression Tracking")]
    public string currentLevel = "";
}
