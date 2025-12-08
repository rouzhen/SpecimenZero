using UnityEngine;

public class ButtonSFXPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;

    public void PlayButtonPushSFX()
    {
        audioSource.PlayOneShot(soundSources.ButtonPressedSFX);
    }
}