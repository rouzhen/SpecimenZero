using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundSources", menuName = "Scriptable Objects/SoundSources")]
public class SoundSources : ScriptableObject
{
    [Header("Character SFX")]
    public AudioClip Jumping;
    public AudioClip Swapping;
    public AudioClip Dying;
    public AudioClip[] Floating;
    public AudioClip[] Pushing;
    public AudioClip[] Running;

    [Header("In-Game SFX")]
    public AudioClip KeyCollect;
    public AudioClip KeyDrop;
    public AudioClip DoorOpening;
    public AudioClip DoorClosing;

    [Header("UI SFX")]
    public AudioClip UIInteraction;

    [Header("BG SFX")]
    public AudioClip InGameBGM;
    public AudioClip MainMenuBGM;


}
