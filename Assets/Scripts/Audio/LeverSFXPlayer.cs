using UnityEngine;

public class LeverSFXPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;

    public void PlayLeverSFX()
    {
        if (soundSources == null || soundSources.LeverSFX == null)
            return;

        audioSource.PlayOneShot(soundSources.LeverSFX);
    }
}