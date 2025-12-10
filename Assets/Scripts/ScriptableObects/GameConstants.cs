using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "GameConstants", menuName = "Scriptable Objects/GameConstants")]
public class GameConstants : ScriptableObject
{
    [Header("Env-related Values")]
    public float InitialSaturation = -80f;
    public int DeathCounter = 0;
    [Header("Player-related Values")]
    public float PlayerAccelX = 20f;
    public float PlayerMaxSpeedX = 20f;
    public float PlayerDeccelX = 10f;
    public float InitJumpSpeed = 4f;
    public float FallGravityScale = 2f;
    public float RiseGravityScale = 1.5f;

    public float PlayerJumpForce = 8f;
    public float PlayerFallingForce = 5f;
    public float PlayerInitialFallingSpeed = 5f;
    public float PlayerGroundCheckDistance = 0.8f;
    public float PlayerGroundCheckBoxWidth = 0.8f;
    public float PlayerGroundCheckBoxHeight = 0.05f;
    public float InteractBoxOffset = 1f;
    public float swapDisableTime = 0.5f;
    public Vector2 InteractBoxSize = new Vector2(1f, 1f);

    public float flyAccel = 10f;
    public float flyMaxSpeed = 10f;

    [Header("Stage-specific Variables")]
    public float MaxCorruptionTime = 10f;
    public int NumberOfMemoryShards = 1;
    [Header("Heat / Frozen")]
    public float frozenAccelMultiplier = 0.5f;
    public float frozenDeccelMultiplier = 0.03f;
    public float heatDeltaTemperaturePerSec = 0.25f;
    public float frozenDeltaTemperaturePerSec = 0.25f;
    public float restoreDeltaTemperaturePerSec = 1f;

    [Header("Layers")]
    public LayerMask groundLayer;
    public LayerMask oneWayGroundLayer;
    public LayerMask playerLayer;
    public LayerMask voidLayer;
    public LayerMask trapLayer;
    public LayerMask physicalLayer;
    public LayerMask abstractLayer;


    [Header("Camera")]
    public float cameraSmoothSpeed = 5f;
    public Vector3 cameraOffset = Vector3.zero;

    [Header("In Game - Game Events")]
    public SimpleGameEvent onPlayerDie;
    public SimpleGameEvent onEnableDeadUI;
    public SimpleGameEvent onGameRestart;
    public SimpleGameEvent onGamePause;
    public SimpleGameEvent onGameResume;
    public SimpleGameEvent onSceneChange;
    public SimpleGameEvent onKeyCollect;
    public SimpleGameEvent onKeyDrop;
    public FloatGameEvent onCorrupt;
    public SimpleGameEvent onPlayerSwap;
    public SimpleGameEvent onPlayerRun;
    public SimpleGameEvent onPlayerStopRunning;
    public SimpleGameEvent onPlayerJump;
    public SimpleGameEvent onButtonPushed;
    public SimpleGameEvent onMemoryTouched;
    public SimpleGameEvent onFogOff;
    public SimpleGameEvent onForceSwap;
    public SimpleGameEvent onLevelClear;
    [Header("UI - Game Events")]
    public ImageGameEvent onEnableIngameCG;
    public SimpleGameEvent onDisableIngameCG;
    [Header("Cut Scene - Game Events")]
    public SimpleGameEvent OnEnableDialogue;
    public SimpleGameEvent OnDisableDialogue;

    [Header("Prefabs")]
    public GameObject keyPrefab;

    [Header("UI")]
    public bool isMuted = false;
    [Header("Sounds")]
    public AudioMixerGroup BGMMixer;
    public AudioMixerGroup SFXMixer;
    public float MusicVolume = 1f;
    public float SFXVolume = 1f;
    [Header("Cut Scene")]
    public float CPS = 60f;
}
