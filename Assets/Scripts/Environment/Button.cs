using UnityEngine;

public class ButtonTrapController : MonoBehaviour
{
    public enum ActionType
    {
        Toggle,     // On → Off, Off → On
        Activate,   // Always turn on
        Deactivate  // Always turn off
    }

    [Header("What happens when the button is pressed")]
    public ActionType action = ActionType.Toggle;

    [Header("Objects affected by the button")]
    public Behaviour[] affectedScripts; 
    // Drag any script here (Moving_Platform, Projectile, RotatingPlatform, SpikeTrap, etc.)

    public GameObject[] affectedObjects;
    // for enabling/disabling entire GameObjects

    public void PressButton()
    {
        // Handle scripts
        foreach (var script in affectedScripts)
        {
            if (script == null) continue;

            switch (action)
            {
                case ActionType.Toggle:
                    script.enabled = !script.enabled;
                    break;

                case ActionType.Activate:
                    script.enabled = true;
                    break;

                case ActionType.Deactivate:
                    script.enabled = false;
                    break;
            }
        }

        // Handle entire GameObjects
        foreach (var obj in affectedObjects)
        {
            if (obj == null) continue;

            switch (action)
            {
                case ActionType.Toggle:
                    obj.SetActive(!obj.activeSelf);
                    break;

                case ActionType.Activate:
                    obj.SetActive(true);
                    break;

                case ActionType.Deactivate:
                    obj.SetActive(false);
                    break;
            }
        }
    }
}
