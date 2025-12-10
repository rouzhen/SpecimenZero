using UnityEngine;

public class FrostActivator : MonoBehaviour
{
    public FrostEffect frost;        // Drag your Main Camera here
    public float fadeSpeed = 2f;

    private bool insideFrozenZone = false;

    private void OnTriggerEnter2D(Collider2D col)
    {
        Debug.Log("ENTER: " + col.name);

        if (col.CompareTag("Frozen"))
        {
            Debug.Log("FROZEN ZONE DETECTED");
            insideFrozenZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        Debug.Log("EXIT: " + col.name);

        if (col.CompareTag("Frozen"))
        {
            Debug.Log("LEFT FROZEN ZONE");
            insideFrozenZone = false;
        }
    }

    private void Update()
    {
        float target = insideFrozenZone ? 1f : 0f;
        frost.FrostAmount = Mathf.Lerp(frost.FrostAmount, target, fadeSpeed * Time.deltaTime);
    }
}
