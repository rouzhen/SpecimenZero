using UnityEngine;

public class LeverDisplay : MonoBehaviour
{
    [Header("Settings")]
    public SpriteRenderer leverSprite;
    public Color offColor = Color.red;
    public Color onColor = Color.green;

    private bool isOn = false;

    void Start()
    {
        // Set initial color
        UpdateVisuals();
    }

    // Call this function when the player clicks/interacts
    public void ToggleLever()
    {
        isOn = !isOn; 
        UpdateVisuals();
        Debug.Log("Lever is now: " + (isOn ? "ON" : "OFF"));
    }

    void UpdateVisuals()
    {
        if (isOn)
        {
            // Change color to Green
            leverSprite.material.color = onColor;
        }
        else
        {
            // Change color to Red
            leverSprite.material.color = offColor;
        }
    }
}