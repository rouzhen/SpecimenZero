using UnityEngine;
using System.Collections;

public class CrumbleBridgeTile : MonoBehaviour
{
    [SerializeField] private float crumbleDelay = 1.5f;  // Wait 1.5 seconds before falling
    [SerializeField] private float fallSpeed = 2f;        // How fast it falls

    private bool isPlayerOnTile = false;
    private bool hasFallen = false;
    private Rigidbody2D rb;
    private Collider2D tileCollider;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        tileCollider = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Echo") && !hasFallen)
        {
            isPlayerOnTile = true;
            StartCoroutine(WaitThenFall());
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Echo"))
        {
            isPlayerOnTile = false;
        }
    }

    private IEnumerator WaitThenFall()
    {
        // Wait for delay
        float timer = 0f;
        while (timer < crumbleDelay && isPlayerOnTile)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        // If player still on tile, make it fall
        if (isPlayerOnTile)
        {
            hasFallen = true;
            tileCollider.enabled = false;

            rb.gravityScale = 1f;          

            Destroy(gameObject, 3f);
        }
    }
}
