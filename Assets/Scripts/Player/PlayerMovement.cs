using System;
using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    [Header("Frozen Platform")]
    public bool isFrozen = false;
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    // PRIVATE
    private Rigidbody2D rb;
    private Collider2D cd;
    private SpriteRenderer sr;
    private Animator animator;
    private int dir;
    [NonSerialized] public bool isGrounded = false;
    private bool running = false;
    private bool jumpPressed = false;
    private Vector2 boxCenter;
    private Vector2 groundBoxSize;
    [NonSerialized] public bool outOfBody = false;
    [NonSerialized] public bool setVelZero = false;


    void Start()
    {
        // GET components
        rb = gameObject.GetComponent<Rigidbody2D>();
        cd = gameObject.GetComponent<Collider2D>();
        sr = gameObject.GetComponent<SpriteRenderer>();
        animator = gameObject.GetComponent<Animator>();
    }
    void OnEnable()
    {
        running = false;
    }

    void Update()
    {
        // Animation set for outOfBody
        if (playerStatus.twoBody) { animator.SetBool("outOfBody", outOfBody); }

        // Player Position Storing
        playerStatus.position = transform.position;

        animator.SetBool("run", math.abs(rb.linearVelocityX) > 0.1);
        // Jump Animation

        if (!isGrounded)
        {
            if (rb.linearVelocityY > 0)
            {
                animator.SetBool("jump", true);
            }
            else
            {
                animator.SetBool("jump", false);
            }
        }
        else
        {
            animator.SetBool("jump", false);
        }

        // Visual control
        animator.SetBool("isGrounded", isGrounded);
        animator.SetBool("fall", !isGrounded && (rb.linearVelocityY <= 0.1));
        animator.SetBool("jump", !isGrounded && (rb.linearVelocityY > 0.1));

    }

    public void PlayerDie()
    {
        // TODO
    }

    void FixedUpdate()
    {
        if (playerStatus.swapping)
        {
            rb.constraints |= RigidbodyConstraints2D.FreezePosition;
            dir = 0;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        if (setVelZero)
        {
            rb.linearVelocity = Vector2.zero;
            setVelZero = false;
        }
        if (outOfBody) return;
        if (playerStatus.disableInput) return;

        float dt = Time.deltaTime;

        // Movement (x axis)
        Move(dir);

        // Running Check (for SFX)
        RunningCheck();

        // Fall
        // Fall();
        ApplyBetterGravity();

        // Ground check & jump
        boxCenter = new Vector2(cd.bounds.center.x, cd.bounds.min.y);
        groundBoxSize = new Vector2(
            cd.bounds.size.x * gameConstants.PlayerGroundCheckBoxWidth,
            gameConstants.PlayerGroundCheckBoxHeight
        );

        int mask = gameConstants.groundLayer | gameConstants.oneWayGroundLayer | gameConstants.physicalLayer;

        var hit = Physics2D.BoxCast(
            boxCenter,
            groundBoxSize,
            0f,
            Vector2.down,
            gameConstants.PlayerGroundCheckDistance,
            mask
        );
        isGrounded = hit.collider != null;
        if (hit.collider != null)
        {
            if (hit.collider.CompareTag("Frozen"))
            {
                isFrozen = true;  // 예시
            }
            else
            {
                isFrozen = false;
            }
        }

        if (jumpPressed && isGrounded)
        {
            gameConstants.onPlayerJump.Raise();
            rb.linearVelocity = new Vector2(rb.linearVelocityX, gameConstants.InitJumpSpeed);
            rb.AddForce(Vector2.up * gameConstants.PlayerJumpForce, ForceMode2D.Impulse);
            jumpPressed = false;
        }

        // velocity clamp
        if (rb.linearVelocityY > 7)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocityX, math.max(7, rb.linearVelocityY));
        }

        // Temperature reset
        if (playerStatus.temperature < 0)
            playerStatus.temperature = math.min(0, playerStatus.temperature + gameConstants.restoreDeltaTemperaturePerSec * dt);

        if (playerStatus.temperature > 0)
            playerStatus.temperature = math.max(0, playerStatus.temperature - gameConstants.restoreDeltaTemperaturePerSec * dt);
    }

    public void ApplyBetterGravity()
    {
        if (rb.linearVelocity.y < 0f)
        {
            // 떨어지는 중
            rb.gravityScale = gameConstants.FallGravityScale;
        }
        else
        {
            // 올라가는 중 또는 거의 정점 근처
            rb.gravityScale = gameConstants.RiseGravityScale;
        }
    }
    public void Fall()
    {
        // Additional Gravity when falling (for smooth control)
        var v = rb.linearVelocity;
        if (v.y < 0)
        {
            v.y -= gameConstants.PlayerFallingForce * Time.fixedDeltaTime;
        }
        rb.linearVelocity = v;
    }

    void RunningCheck()
    {
        // Running?
        var tempRunning = isGrounded && (math.abs(rb.linearVelocityX) > 0.1);
        if ((!running) && tempRunning) { gameConstants.onPlayerRun.Raise(); }
        if (running && (!tempRunning)) { gameConstants.onPlayerStopRunning.Raise(); }
        running = tempRunning;
    }

    void OnJump(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            jumpPressed = true;
        }

        if (context.canceled)
            jumpPressed = false;
    }

    void ResetPosition()
    {
        transform.position = new Vector3(0, 0, 0);
        jumpPressed = false;
    }

    public void Move(int dir)
    {
        if (playerStatus.disableInput) return;
        // Debug.Log($"Dir value {dir}");
        var v = rb.linearVelocity;
        float targetVX = dir * gameConstants.PlayerMaxSpeedX;
        float accel = gameConstants.PlayerAccelX;
        float deccel = gameConstants.PlayerDeccelX;

        if (isFrozen)
        {
            accel *= gameConstants.frozenAccelMultiplier;
            deccel *= gameConstants.frozenDeccelMultiplier;
        }
        if (dir != 0)
        {
            v.x = Mathf.MoveTowards(v.x, targetVX, accel * Time.fixedDeltaTime);

            if (Mathf.Abs(v.x) > gameConstants.PlayerMaxSpeedX)
                v.x = Mathf.Sign(v.x) * gameConstants.PlayerMaxSpeedX;
        }
        else
        {
            if (!isFrozen) v.x = Mathf.MoveTowards(v.x, 0f, deccel * Time.fixedDeltaTime);
        }

        rb.linearVelocity = v;
    }

    public void Facing(int dir)
    {
        if (dir < 0)
        {
            sr.flipX = true;
        }
        else if (dir > 0)
        {
            sr.flipX = false;
        }
    }

    public void MoveCheck(int value)
    {
        if (playerStatus.disableInput) return;
        dir = value;
        Facing(dir);
    }

    public void Jump(bool b)
    {
        jumpPressed = b;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = isGrounded ? Color.green : Color.red;
        Gizmos.DrawWireCube(boxCenter, groundBoxSize);
    }
}
