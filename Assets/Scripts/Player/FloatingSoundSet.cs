using UnityEngine;

public class FloatingSoundSet : MonoBehaviour
{
    public PlayerStatus playerStatus;
    public AudioSource floatingAudioSource;
    public SoundSources soundSources;
    void Awake()
    {
        if (playerStatus.voidMode)
        {
            floatingAudioSource.clip = soundSources.Floating;
            floatingAudioSource.loop = true;

        }

    }

    public void PlayFloatSFX()
    {
        floatingAudioSource.Play();
    }

    public void PauseFloatSFX()
    {
        floatingAudioSource.Pause();
    }

    public void ControlFloatingSFX()
    {
        if (playerStatus.voidMode)
        {
            PlayFloatSFX();
        }
        else PauseFloatSFX();
    }
}
