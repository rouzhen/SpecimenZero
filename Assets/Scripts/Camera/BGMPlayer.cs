using UnityEngine;
using UnityEngine.SceneManagement;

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
        if (soundSources == null)
            return;

        // Special-case Stage 1-1 (and its intro cutscene) BGM
        var sceneName = SceneManager.GetActiveScene().name;
        if ((sceneName == "1-1" || sceneName == "GameStartCutScene") && soundSources.Stage1_1BGM)
        {
            audioSource.clip = soundSources.Stage1_1BGM;
            audioSource.loop = true;
            return;
        }

        var playlist = soundSources.bgmPlaylist;
        if (playlist != null && playlist.Count > 0)
        {
            int index = PlayerPrefs.GetInt("BGMPlaylistIndex", 0);
            index = Mathf.Clamp(index, 0, playlist.Count - 1);
            audioSource.clip = playlist[index];
            audioSource.loop = true;

            // advance and save for next scene load
            index = (index + 1) % playlist.Count;
            PlayerPrefs.SetInt("BGMPlaylistIndex", index);
        }
        else
        {
            audioSource.clip = soundSources.InGameBGM;
            audioSource.loop = true;
        }
    }
}
