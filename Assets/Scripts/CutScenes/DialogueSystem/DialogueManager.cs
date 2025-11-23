using System.Collections;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public PlayerStatus playerStatus;

    void Start()
    {
        Transform child = transform.Find(playerStatus.eventName);
        if (child != null)
        {
            var dStarter = child.GetComponent<DialogueStarter>();
            if (dStarter != null)
            {
                Debug.Log($"[RestartDialogue] Starting dialogue: {playerStatus.eventName}");
                dStarter.StartDialogue();
            }
            else
            {
                Debug.LogWarning($"[RestartDialogue] {playerStatus.eventName} has no DialogueStarter component.");
            }
        }
        else
        {
            Debug.LogWarning($"[RestartDialogue] Cannot find child object '{playerStatus.eventName}' under {transform.name}");
        }
    }
}
