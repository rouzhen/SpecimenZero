using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundSources", menuName = "Scriptable Objects/SoundSources")]
public class SoundSources : ScriptableObject
{
    [Header("Character SFX")]
    public AudioClip Jumping;
    public AudioClip Swapping;
    public AudioClip Dying;
    public AudioClip Floating;
    public AudioClip Running;
    public AudioClip[] Pushing;
    public AudioClip SwapSFX;

    [Header("Env SFX")]
    public AudioClip KeyCollect;
    public AudioClip KeyDrop;
    public AudioClip DoorOpening;
    public AudioClip DoorClosing;
    public AudioClip ButtonPushed;
    public AudioClip FogVanishing;
    public AudioClip MemoryTouched;
    public AudioClip SpikeTrapFalling;
    public AudioClip MovingPlatform;
    public AudioClip ButtonPressedSFX;
    public AudioClip LeverSFX;

    [Header("UI SFX")]
    public AudioClip UIInteraction;
    public AudioClip DialogueInteraction;
    public AudioClip LevelSelectBGM;

    [Header("BG SFX")]
    public AudioClip InGameBGM;
    public AudioClip MainMenuBGM;
    [Tooltip("Specific BGM to use for Stage 1-1 (and its intro cutscene).")]
    public AudioClip Stage1_1BGM;
    
    [Header("BGM Playlist")]
    public List<AudioClip> bgmPlaylist = new List<AudioClip>();

    [Header("CutScene SFX ")]
    public AudioClip Explosion;
}
