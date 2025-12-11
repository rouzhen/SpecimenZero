using System;
using Unity.Mathematics;
using UnityEngine;

public class VoidMovement : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;
    [NonSerialized] public int frozenCount = 0;
    [NonSerialized] public int heatCount = 0;

    private Vector2 inputDir;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Corruption cr;


    void OnEnable()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        cr = GetComponent<Corruption>();
    }

    void Update()
    {
        // Player Position Storing
        if (!playerStatus.twoBody) { playerStatus.position = transform.position; }

        // Cheat command for prof nat
        if (Input.GetKey(KeyCode.N) && Input.GetKey(KeyCode.A) && Input.GetKey(KeyCode.T))
        {
            gameConstants.onLevelClear.Raise();
            gameConstants.onSceneChange.Raise();
        }
        if (Input.GetKey(KeyCode.C) && Input.GetKey(KeyCode.S) && Input.GetKey(KeyCode.D))
        {
            playerStatus.Corruption = -9999999999f;
        }

    }
    void FixedUpdate()
    {
        if (playerStatus.swapping)
        {
            rb.constraints |= RigidbodyConstraints2D.FreezePosition;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        if (playerStatus.disableInput)
            return;
        Fly();
        // Debug.Log(rb.linearVelocity);

        var targetVY = 5f;
        if (playerStatus.temperature < 0)
        {
            targetVY *= TemperatureAccel();
        }
        if (playerStatus.temperature > 0)
        {
            cr.heatCorruptionAccel = TemperatureAccel();
            targetVY *= TemperatureAccel();
        }
        else
        {
            cr.heatCorruptionAccel = 1;
        }

        rb.linearVelocity = new Vector2(rb.linearVelocityX, targetVY);

        float dt = Time.deltaTime;
        var inFrozen = frozenCount > 0;
        var inHeat = heatCount > 0;
        // Debug.Log(playerStatus.temperature);

        if (!inFrozen && playerStatus.temperature < 0)
            playerStatus.temperature = math.min(0, playerStatus.temperature + gameConstants.restoreDeltaTemperaturePerSec * dt);

        if (!inHeat && playerStatus.temperature > 0)
            playerStatus.temperature = math.max(0, playerStatus.temperature - gameConstants.restoreDeltaTemperaturePerSec * dt);

        if (inFrozen)
        {
            Debug.Log($"씨발먼데 {frozenCount}");
            playerStatus.temperature = math.min(0, playerStatus.temperature - gameConstants.frozenDeltaTemperaturePerSec * dt);
        }

        if (inHeat)
            playerStatus.temperature = math.max(0, playerStatus.temperature + gameConstants.heatDeltaTemperaturePerSec * dt);

        playerStatus.temperature = math.clamp(playerStatus.temperature, -1, 1);
    }

    public float TemperatureAccel()
    {
        return math.pow(1 + playerStatus.temperature, 2);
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
        var target = i * gameConstants.flyMaxSpeed * TemperatureAccel();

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

    void OnTriggerEnter2D(Collider2D collision)
    {
        if ((gameConstants.abstractLayer.value & (1 << collision.gameObject.layer)) == 0) return;
        if (collision.CompareTag("Frozen"))
            frozenCount++;
        if (collision.CompareTag("Heated"))
            heatCount++;
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if ((gameConstants.abstractLayer.value & (1 << collision.gameObject.layer)) == 0) return;
        if (collision.CompareTag("Frozen"))
            frozenCount--;
        if (collision.CompareTag("Heated"))
            heatCount--;
    }
}
