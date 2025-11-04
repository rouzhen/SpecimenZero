using System;
using UnityEngine;

public class VoidMovement : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;
    [NonSerialized] public bool disableMove;

    private Vector2 inputDir;
    private Rigidbody2D rb;
    private SpriteRenderer sr;


    void OnEnable()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Player Position Storing
        playerStatus.position = transform.position;
    }
    void FixedUpdate()
    {
        if (disableMove)
            return;
        Fly();
    }

    public void OnFly(Vector2 dir)
    {
        inputDir = dir;
    }

    public void Fly()
    {
        var v = rb.linearVelocity;

        var i = inputDir;
        Facing(i);
        if (i.sqrMagnitude > 1f) i.Normalize();
        var target = i * gameConstants.flyMaxSpeed;

        var newV = Vector2.MoveTowards(v, target, gameConstants.flyAccel * Time.fixedDeltaTime);
        rb.linearVelocity = newV;
    }

    public void Facing(Vector2 dir)
    {
        if (dir.x < 0)
        {
            sr.flipX = true;
        }
        else if (dir.x > 0)
        {
            sr.flipX = false;
        }
    }
}
