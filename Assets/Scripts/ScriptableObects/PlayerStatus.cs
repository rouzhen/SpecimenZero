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
    public bool disableInput = false;
    public float Corruption = 0;
    public int MemoryCollection = 0;
    public bool swapping = false;
    public float temperature = 0; // [-1, 1]


    [Header("Player Progression Tracking")]
    public string currentLevel = "";
    public bool twoBody = false;

    [Header("Environment Interaction Tracking")]
    public bool inFog = false;

    [Header("Cut Scene Event")]
    public string eventName = "Intro_Cutscene";
}
