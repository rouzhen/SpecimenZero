using UnityEngine;

public class DoorSounds : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;
    public void PlayDoorOpenSFX()
    {
        audioSource.PlayOneShot(soundSources.DoorOpening);
    }
    public void PlayDoorCloseSFX()
    {
        audioSource.PlayOneShot(soundSources.DoorClosing);
    }
}
