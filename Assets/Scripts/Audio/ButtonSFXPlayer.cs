using UnityEngine;

public class ButtonSFXPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;

    public void PlayButtonPushSFX()
    {
        if (soundSources == null || soundSources.ButtonPushed == null)
            return;

        audioSource.PlayOneShot(soundSources.ButtonPressedSFX);
    }
}