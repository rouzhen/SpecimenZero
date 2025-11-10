using UnityEngine;

public class GreenTileButton : MonoBehaviour
{
    public GameObject openingWall; // assign the parent OpeningWall
    private void Reset()
    {
        // If left empty, auto-assign parent
        if (!openingWall) openingWall = transform.parent ? transform.parent.gameObject : null;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        openingWall.SetActive(false); //disables parent and children

        // Optional: one-shot trigger
        GetComponent<Collider2D>().enabled = false;
    }
}