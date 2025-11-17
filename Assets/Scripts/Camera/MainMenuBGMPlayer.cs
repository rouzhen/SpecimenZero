using UnityEngine;

public class MainMenuBGMPlayer : MonoBehaviour
{
    public AudioSource audioSource;
    public SoundSources soundSources;

    void Start()
    {
        SetupMainMenuBGM();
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

    public void SetupMainMenuBGM()
    {
        audioSource.clip = soundSources.MainMenuBGM;
        audioSource.loop = true;
    }
}
