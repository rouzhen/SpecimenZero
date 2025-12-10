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
        if (soundSources == null)
            return;

        var playlist = soundSources.bgmPlaylist;
        if (playlist != null && playlist.Count > 0)
        {
            int index = PlayerPrefs.GetInt("BGMPlaylistIndex", 0);
            index = Mathf.Clamp(index, 0, playlist.Count - 1);
            audioSource.clip = playlist[index];
            audioSource.loop = true;

            index = (index + 1) % playlist.Count;
            PlayerPrefs.SetInt("BGMPlaylistIndex", index);
        }
        else
        {
            audioSource.clip = soundSources.MainMenuBGM;
            audioSource.loop = true;
        }
    }
}
