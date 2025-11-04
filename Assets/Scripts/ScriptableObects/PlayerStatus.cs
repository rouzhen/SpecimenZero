using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStatus", menuName = "Scriptable Objects/PlayerStatus")]
public class PlayerStatus : ScriptableObject
{
    // Tracking Character's status
    public GameObject playerObject;
    public Vector3 position = Vector3.zero;
    public bool voidMode = false;

    // Tracking Player's status
    public string currentLevel = "";
}
