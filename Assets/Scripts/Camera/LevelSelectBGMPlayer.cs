using UnityEngine;

public class LevelSelectBGMPlayer : MonoBehaviour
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
        audioSource.clip = soundSources.LevelSelectBGM;
        audioSource.loop = true;
    }
}
