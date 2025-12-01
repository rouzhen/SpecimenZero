using UnityEngine;

public class DialogueStarter : MonoBehaviour
{
    [SerializeField]
    private DialogueUIRunner dialogueRunner;

    [SerializeField]
    private DialogueNode startNode;

    public void StartDialogue()
    {
        Debug.Log("Dialogue Triggered from Dialogue Starter");
        if (dialogueRunner && startNode)
            dialogueRunner.Play(startNode);
    }
}
