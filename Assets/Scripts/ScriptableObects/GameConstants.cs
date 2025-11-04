using UnityEngine;

[CreateAssetMenu(fileName = "GameConstants", menuName = "Scriptable Objects/GameConstants")]
public class GameConstants : ScriptableObject
{
    public float PlayerAccelX = 20f;
    public float PlayerMaxSpeedX = 20f;
    public float maxSpeedX = 30f;
    public float PlayerJumpForce = 8f;
    public float PlayerGroundCheckDistance = 0.8f;

    public float flyAccel = 10f;
    public float flyMaxSpeed = 10f;

    // LAYER
    public LayerMask groundLayer;
    public LayerMask playerLayer;
    public LayerMask trapLayer;

    // Camera
    public float cameraSmoothSpeed = 5f;
    public Vector3 cameraOffset = Vector3.zero;

    // Game Events
    public SimpleGameEvent onPlayerDie;
    public SimpleGameEvent onGameRestart;
    public SimpleGameEvent onGamePause;
    public SimpleGameEvent onGameResume;
}
