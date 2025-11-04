using System;
using Unity.Mathematics;
using UnityEditor.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerMovement : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    [NonSerialized] public bool disableMove = false;

    // PRIVATE
    private Rigidbody2D rb;
    private Collider2D cd;
    private SpriteRenderer sr;
    private Animator animator;
    private int dir;
    private bool isGrounded = false;
    private bool jumpPressed = false;
    private bool moving = false;

    void Start()
    {
        // GET components
        rb = gameObject.GetComponent<Rigidbody2D>();
        cd = gameObject.GetComponent<Collider2D>();
        sr = gameObject.GetComponent<SpriteRenderer>();
        animator = gameObject.GetComponent<Animator>();

    }

    void Update()
    {
        // Player Position Storing
        playerStatus.position = transform.position;

        // Visual control
        animator.SetBool("run", math.abs(rb.linearVelocityX) > 0);
        // animator.SetBool("jump", !isGrounded && (rb.linearVelocityY > 0));
        // animator.SetBool("fall", !isGrounded && (rb.linearVelocityY <= 0));
    }

    public void PlayerDie()
    {
        // TODO
    }

    void FixedUpdate()
    {
        if (disableMove)
            return;

        // Movement (x axis)
        if (moving)
            Move(dir);

        // Ground check & jump
        isGrounded = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            gameConstants.PlayerGroundCheckDistance,
            gameConstants.groundLayer
        );

        if (jumpPressed && isGrounded)
        {
            rb.AddForce(Vector2.up * gameConstants.PlayerJumpForce, ForceMode2D.Impulse);
            jumpPressed = false;
        }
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
        var v = rb.linearVelocity;
        if (dir != 0)
        {
            float targetVX = dir * gameConstants.maxSpeedX;
            float accel = gameConstants.PlayerAccelX;

            v.x = Mathf.MoveTowards(v.x, targetVX, accel * Time.fixedDeltaTime);

            if (Mathf.Abs(v.x) > gameConstants.maxSpeedX)
                v.x = Mathf.Sign(v.x) * gameConstants.maxSpeedX;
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
        if (disableMove) return;
        dir = value;
        Facing(dir);
        moving = dir != 0;
    }

    public void Jump(bool b)
    {
        jumpPressed = b;
    }
}
