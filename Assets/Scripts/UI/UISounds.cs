using UnityEngine;

public class UISounds : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;
    public void PlayUIInterationSFX()
    {
        audioSource.PlayOneShot(soundSources.UIInteraction);
    }
}
