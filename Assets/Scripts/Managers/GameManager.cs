using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;
    public string nextSceneName;
    public int numberOfMemoryShards = 1; // number of memory shards existing in this stage
    public float maxCorruptionTime = 20f; // limitation of void mode usage
    public int level; // 0 for Tutorial!
    public bool isMuted = false;

    void Awake()
    {
        // Soft Reset Player Status
        SoftResetPlayerStatus();

        // Set Stage-Specific values to GC
        gameConstants.MaxCorruptionTime = maxCorruptionTime;
        gameConstants.NumberOfMemoryShards = numberOfMemoryShards;
    }

    float ToDecibel(float v)
    {
        if (v <= 0.0001f) return -80f;
        return Mathf.Log10(v) * 20f;
    }
    void VolumeChange(AudioMixerGroup mixerGroup, string exposedParam, float volume01)
    {
        mixerGroup.audioMixer.SetFloat(exposedParam, ToDecibel(volume01));
    }
    public void OnSFXVolumeChange(float volume)
    {
        VolumeChange(gameConstants.SFXMixer, "SFXVolume", volume);
    }

    public void OnBGMVolumeChange(float volume)
    {
        VolumeChange(gameConstants.BGMMixer, "BGMVolume", volume);
    }

    public void OnRestartGame()
    {
        // THIS FUNCTION SHOULD BE ONLY INVOKED BY EVENTLISTNER
        // PLS DON'T CALL THIS FUNCTION VIA INSPECTOR OR CODE

        // Soft Reset Player Status
        SoftResetPlayerStatus();

        // Reset Timescale
        Time.timeScale = 1f;

        // Scene Reload
        var currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    public void onChangeScene()
    {
        // Soft Reset Player Status
        SoftResetPlayerStatus();

        SceneManager.LoadScene(nextSceneName);
        return;
    }

    public void SoftResetPlayerStatus()
    {
        // Reset player status
        playerStatus.voidMode = false;
        playerStatus.holdingKey = false;
        playerStatus.Corruption = 0f;
        playerStatus.disableInput = false;
        playerStatus.MemoryCollection = 0;
    }

    // Pause Game Logic
    public void PauseGame()
    {
        Time.timeScale = 0f;
    }

    // Continue Game Logic
    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }

    // Mute Game Logic
    public void MuteUnmuteGame()
    {
        // MUTE EVERYTHING
        if (isMuted == false)
        {
            AudioListener.volume = 0f;
            isMuted = true;
        }
        else
        {
            AudioListener.volume = 1f;
            isMuted = false;
        }
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void ReturnToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("LevelSelect");
    }

    public void UpdateLevelCleared()
    {
        var path = Path.Combine(Application.persistentDataPath, "LevelProgression.jsonl");
        var progresses = LevelManager.LoadAll(path);

        var currentScene = SceneManager.GetActiveScene().name;
        var updated = false;

        for (int i = 0; i < progresses.Count; i++)
        {
            var p = progresses[i];
            if (string.Equals(p.sceneName, currentScene, StringComparison.Ordinal))
            {
                if (!p.cleared)
                {
                    p.cleared = true;
                    LevelManager.SaveAll(path, progresses);
                }
                updated = true;
                break;
            }
        }

        if (!updated)
        {
            Debug.LogWarning($"[UpdateLevelCleared] Scene '{currentScene}' not found in {path}.");
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        // stops Play mode while in Editor
        EditorApplication.isPlaying = false;
#else
        // quits standalone player
        Application.Quit();
#endif
    }


    // All scene change
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Level_One (1)- rz");
    }
}
