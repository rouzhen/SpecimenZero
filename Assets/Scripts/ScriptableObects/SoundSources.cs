using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundSources", menuName = "Scriptable Objects/SoundSources")]
public class SoundSources : ScriptableObject
{
    [Header("Character SFX")]
    public AudioClip jumping;
    public AudioClip swapping;
    public AudioClip[] floating;
    public AudioClip[] pushing;
    public AudioClip[] running;

    // [Header("Character SFX Status")]
}
