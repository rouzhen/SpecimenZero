using UnityEngine;

public class LeverSFXPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;

    public void PlayLeverSFX()
    {
        audioSource.PlayOneShot(soundSources.LeverSFX);
    }
}