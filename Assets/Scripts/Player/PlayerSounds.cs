using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;

    private int runningIndex = 0;
    private int floatingIndex = 0;
    private int pushingIndex = 0;

    public void PlayJumpSFX()
    {
        audioSource.PlayOneShot(soundSources.Jumping);
    }

    public void PlayDieSFX()
    {
        audioSource.PlayOneShot(soundSources.Dying);
    }

    public void PlayKeyDropSFX()
    {
        audioSource.PlayOneShot(soundSources.KeyDrop);
    }

    public void PlayKeyCollectSFX()
    {
        audioSource.PlayOneShot(soundSources.KeyCollect);
    }

    public void PlayPushSFX()
    {
        if (soundSources.Pushing.Length == 0)
            return;
        AudioClip clip = soundSources.Pushing[pushingIndex];
        audioSource.PlayOneShot(clip);
        pushingIndex = (pushingIndex + 1) % soundSources.Pushing.Length;
    }
}
