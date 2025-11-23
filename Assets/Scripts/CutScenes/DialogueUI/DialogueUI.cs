using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    void Awake()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);
    }

    public void OnEnableDialogue()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(true);
    }

    public void OnDisableDialogue()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);
    }

}
