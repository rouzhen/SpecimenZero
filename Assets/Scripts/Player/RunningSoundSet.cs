using UnityEngine;

public class RunningSoundSet : MonoBehaviour
{
    public PlayerStatus playerStatus;
    public AudioSource runningAudioSource;
    public SoundSources soundSources;
    void Awake()
    {
        runningAudioSource.clip = soundSources.Running;
        runningAudioSource.loop = true;
    }

    public void PlayRunSFX()
    {
        runningAudioSource.Play();
        // Debug.Log("playRun");
    }

    public void PauseRunSFX()
    {
        runningAudioSource.Pause();
        // Debug.Log("pauseRun");
    }

    void Update()
    {
        if (playerStatus.voidMode) PauseRunSFX();
    }

}
