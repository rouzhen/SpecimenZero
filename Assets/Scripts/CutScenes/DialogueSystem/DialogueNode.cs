using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[System.Serializable]
public class CGToggle
{
    public GameObject target;
    public bool visible;
}

public class DialogueNode : MonoBehaviour
{
    public List<string> lines = new();
    public Sprite background;
    public DialogueNode next;
    public UnityEvent ExitFunction;
    [Header("Audio")]
    [Tooltip("Optional: SFX to play when this node starts typing.")]
    public AudioClip nodeSFX;
    [Range(0f,1f)] public float nodeSFXVolume = 1f;
    [Tooltip("Optional: Multiple SFX clips to play concurrently when this node starts.")]
    public List<AudioClip> nodeSFXSet = new();
    [Header("UI Toggles")]
    public bool showStandingCG = false;
    [Tooltip("Optional: Toggle any CG GameObjects on/off for this node.")]
    public List<CGToggle> cgToggles = new();

    [TextArea]
    public string label = "PLS make a memo about what this dialogue node does";

    public virtual DialogueNode GetNext(PlayerStatus ps) => next;
}
