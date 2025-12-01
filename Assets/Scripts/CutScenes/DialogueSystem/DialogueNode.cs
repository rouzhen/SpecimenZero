using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogueNode : MonoBehaviour
{
    public List<string> lines = new();
    public Sprite background;
    public DialogueNode next;
    public UnityEvent ExitFunction;

    [TextArea]
    public string label = "PLS make a memo about what this dialogue node does";

    public virtual DialogueNode GetNext(PlayerStatus ps) => next;
}
