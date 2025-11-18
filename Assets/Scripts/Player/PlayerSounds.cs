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

    public void PlayRunSFX()
    {
        if (soundSources.Running.Length == 0)
            return;
        AudioClip clip = soundSources.Running[runningIndex];
        audioSource.PlayOneShot(clip);
        runningIndex = (runningIndex + 1) % soundSources.Running.Length;
    }

    public void PlayFloatSFX()
    {
        if (soundSources.Floating.Length == 0)
            return;
        AudioClip clip = soundSources.Floating[floatingIndex];
        audioSource.PlayOneShot(clip);
        // this will cycle through the floating sounds
        floatingIndex = (floatingIndex + 1) % soundSources.Floating.Length;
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
