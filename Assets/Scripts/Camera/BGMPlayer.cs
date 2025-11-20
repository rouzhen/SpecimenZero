using UnityEngine;

public class BGMPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;
    void Start()
    {
        SetupBGM();
        PlayBGM();
    }
    public void PlayBGM()
    {
        audioSource.Play();
    }
    public void PauseBGM()
    {
        audioSource.Pause();
    }
    public void ResumeBGM()
    {
        audioSource.UnPause();
    }
    public void SetupBGM()
    {
        audioSource.clip = soundSources.InGameBGM;
        audioSource.loop = true;
    }
}
