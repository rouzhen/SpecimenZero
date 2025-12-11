using System;
using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Game References")]
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    [Header("Scene Transition Settings")]
    public CanvasGroup fadeCanvas;
    public bool useFade = true;

    [UnityEngine.Range(0.1f, 5f)]
    public float fadeDuration = 1.0f;
    public string nextSceneName;

    [Header("Level Settings")]
    public int numberOfMemoryShards = 1;
    public float maxCorruptionTime = 20f;
    public int level;
    public bool isMuted = false;

    void Awake()
    {
        // Ensure Canvas exists and blocks rays so clicks don't go through during fade
        if (fadeCanvas != null)
        {
            fadeCanvas.blocksRaycasts = true;
        }

        // Soft Reset Player Status
        SoftResetPlayerStatus();

        // Set Stage-Specific values to GC
        gameConstants.MaxCorruptionTime = maxCorruptionTime;
        gameConstants.NumberOfMemoryShards = numberOfMemoryShards;
    }

    void Start()
    {
        if (useFade && fadeCanvas != null)
        {
            fadeCanvas.alpha = 1f;
            fadeCanvas.gameObject.SetActive(true);
            StartCoroutine(FadeRoutine(0f));
        }
    }

    float ToDecibel(float v)
    {
        if (v <= 0.0001f)
            return -80f;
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
        // SoftResetPlayerStatus();
        Time.timeScale = 1f;

        AudioListener.volume = isMuted ? 0f : 1f;

        if (useFade)
        {
            FadeScreen(SceneManager.GetActiveScene().name);
        }
        else
        {
            var currentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(currentScene.buildIndex);
        }
    }

    public void onChangeScene()
    {
        // SoftResetPlayerStatus();

        if (useFade)
            FadeScreen(nextSceneName);
        else
            SceneManager.LoadScene(nextSceneName, LoadSceneMode.Single);
    }

    public void SoftResetPlayerStatus()
    {
        playerStatus.voidMode = false;
        playerStatus.holdingKey = false;
        playerStatus.Corruption = 0f;
        playerStatus.disableInput = false;
        playerStatus.MemoryCollection = 0;
        playerStatus.swapping = false;
        playerStatus.inFog = false;
        playerStatus.temperature = 0;
    }

    public void FadeScreen(string sceneToLoad)
    {
        StopAllCoroutines();
        StartCoroutine(FadeRoutine(1f, () => SceneManager.LoadScene(sceneToLoad)));
    }

    IEnumerator FadeRoutine(float targetAlpha, Action onComplete = null)
    {
        fadeCanvas.gameObject.SetActive(true);
        fadeCanvas.blocksRaycasts = true;

        float startAlpha = fadeCanvas.alpha;
        float time = 0;

        while (time < 1)
        {
            time += Time.unscaledDeltaTime / fadeDuration;
            fadeCanvas.alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.SmoothStep(0, 1, time));
            yield return null;
        }

        fadeCanvas.alpha = targetAlpha;
        bool isVisible = targetAlpha > 0.01f;
        fadeCanvas.blocksRaycasts = isVisible;
        fadeCanvas.gameObject.SetActive(isVisible);

        onComplete?.Invoke();
    }

    // ---------------------------

    public void PauseGame()
    {
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }

    public void MuteUnmuteGame()
    {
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
        if (useFade)
            FadeScreen("MainMenu");
        else
            SceneManager.LoadScene("MainMenu");
    }

    public void ReturnToLevelSelect()
    {
        Time.timeScale = 1f;
        if (useFade)
            FadeScreen("LevelSelect");
        else
            SceneManager.LoadScene("LevelSelect");
    }

    public void UpdateLevelCleared()
    {
        var path = Path.Combine(Application.persistentDataPath, "LevelProgression.jsonl");
        // Ensure LevelManager exists in context, assuming it's a static helper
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
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
