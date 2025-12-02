using UnityEngine;

public class EnvironmentSounds : MonoBehaviour
{
    public AudioSource audioSource;
    public GameConstants gameConstants;
    public SoundSources soundSources;

    public void PlayButtonPushedSFX()
    {
        audioSource.PlayOneShot(soundSources.ButtonPushed);
    }

    public void PlayFogVanishingSFX()
    {
        audioSource.PlayOneShot(soundSources.FogVanishing);
    }

    public void PlayMemoryTouchedSFX()
    {
        audioSource.PlayOneShot(soundSources.MemoryTouched);
    }

    public void PlaySpikeTrapFallingSFX()
    {
        if (soundSources.SpikeTrapFalling != null)
            audioSource.PlayOneShot(soundSources.SpikeTrapFalling);
    }
}
