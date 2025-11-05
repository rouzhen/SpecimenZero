using UnityEditor;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConstants", menuName = "Scriptable Objects/GameConstants")]
public class GameConstants : ScriptableObject
{
    [Header("Variables")]
    public float PlayerAccelX = 20f;
    public float PlayerMaxSpeedX = 20f;
    public float PlayerDeccelX = 10f;
    public float PlayerJumpForce = 8f;
    public float PlayerFallingForce = 5f;
    public float PlayerInitialFallingSpeed = 5f;
    public float PlayerGroundCheckDistance = 0.8f;

    public float flyAccel = 10f;
    public float flyMaxSpeed = 10f;

    [Header("Layers")]
    public LayerMask groundLayer;
    public LayerMask playerLayer;
    public LayerMask trapLayer;

    [Header("Camera")]

    public float cameraSmoothSpeed = 5f;
    public Vector3 cameraOffset = Vector3.zero;

    [Header("Game Events")]

    public SimpleGameEvent onPlayerDie;
    public SimpleGameEvent onGameRestart;
    public SimpleGameEvent onGamePause;
    public SimpleGameEvent onGameResume;

    [Header("Prefabs")]
    public GameObject keyPrefab;
}
