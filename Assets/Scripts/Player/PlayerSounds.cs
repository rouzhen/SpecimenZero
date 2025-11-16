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
        audioSource.PlayOneShot(soundSources.jumping);
    }

    public void PlayRunSFX()
    {
        if (soundSources.running.Length == 0) return;
        AudioClip clip = soundSources.running[runningIndex];
        audioSource.PlayOneShot(clip);
        runningIndex = (runningIndex + 1) % soundSources.running.Length;
    }

    public void PlayFloatSFX()
    {
        if (soundSources.floating.Length == 0) return;
        AudioClip clip = soundSources.floating[floatingIndex];
        audioSource.PlayOneShot(clip);
        floatingIndex = (floatingIndex + 1) % soundSources.floating.Length;
    }

    public void PlayPushSFX()
    {
        if (soundSources.pushing.Length == 0) return;
        AudioClip clip = soundSources.pushing[pushingIndex];
        audioSource.PlayOneShot(clip);
        pushingIndex = (pushingIndex + 1) % soundSources.pushing.Length;
    }
}
