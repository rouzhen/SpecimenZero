using System;
using System.Collections.Generic;
using System.Collections;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [SerializeField]
    Transform[] gridParents;

    [SerializeField]
    Button backButton;

    [SerializeField]
    Button nextButton;

    [SerializeField]
    string jsonlFileName = "LevelProgression.jsonl";

    List<LevelProgress> levelProgresses;
    List<List<Button>> buttonsList;
    int pageIndex = 0;
    [Header("Scene Transition Settings")]
    public CanvasGroup fadeCanvas;
    public bool useFade = true;
    [Range(0.1f, 5f)] public float fadeDuration = 1.0f;

    void Awake()
    {
        if (gridParents == null)
        {
            Debug.LogError("[LevelManager] gridParents is empty");
            return;
        }

        var path = Path.Combine(Application.persistentDataPath, jsonlFileName);
        EnsureDefaultIfMissing(path);

        levelProgresses = LoadAll(path);

        buttonsList = new List<List<Button>>();

        int globalIndex = 0;
        bool prevCleared = true;

        foreach (var parent in gridParents)
        {
            var buttons = parent.GetComponentsInChildren<Button>(true);
            buttonsList.Add(new List<Button>(buttons));

            for (int i = 0; i < buttons.Length; i++)
            {
                if (globalIndex < levelProgresses.Count)
                {
                    var progress = levelProgresses[globalIndex];
                    bool opened = prevCleared; //  || progress.cleared

                    var btn = buttons[i];
                    btn.interactable = opened;

                    int capturedIndex = globalIndex;
                    btn.onClick.RemoveAllListeners(); // ensure no bug
                    btn.onClick.AddListener(() => FadeLevel(levelProgresses[capturedIndex]));

                    prevCleared = progress.cleared;
                }
                else
                {
                    buttons[i].interactable = false;
                    buttons[i].onClick.RemoveAllListeners();
                }

                globalIndex++;
            }
        }

        Page(0);
    }

    void Start()
    {
        if (useFade && fadeCanvas != null)
        {
            fadeCanvas.alpha = 1f;
            fadeCanvas.gameObject.SetActive(true);
            StartCoroutine(FadeRoutine(0f));
        }

        Debug.Log("Save path: " + Application.persistentDataPath);
        var path = System.IO.Path.Combine(Application.persistentDataPath, "LevelProgression.jsonl");
        Debug.Log("File path: " + path);
    }

    public void FadeLevel(LevelProgress progress)
    {
        if (progress == null || string.IsNullOrEmpty(progress.sceneName))
        {
            Debug.LogError("[LevelManager] 잘못된 LevelProgress");
            return;
        }

        string sceneToLoad = progress.sceneName;

        if (progress.sceneName == "1-1")
            sceneToLoad = "GameStartCutScene";

        if (useFade)
        {
            StopAllCoroutines();
            StartCoroutine(FadeRoutine(1f, () => SceneManager.LoadScene(sceneToLoad)));
        }
        else
        {
            SceneManager.LoadScene(sceneToLoad, LoadSceneMode.Single);
        }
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

    void Page(int idx)
    {
        if (buttonsList == null || buttonsList.Count == 0)
            return;

        // idx 보정 + 실제 pageIndex 갱신
        idx = Mathf.Clamp(idx, 0, buttonsList.Count - 1);
        pageIndex = idx;

        // 모든 버튼 숨기기
        for (int p = 0; p < buttonsList.Count; p++)
        {
            var pageButtons = buttonsList[p];
            for (int i = 0; i < pageButtons.Count; i++)
                pageButtons[i].gameObject.SetActive(false);
        }

        // 현재 페이지 버튼만 보이기
        var cur = buttonsList[idx];
        for (int i = 0; i < cur.Count; i++)
            cur[i].gameObject.SetActive(true);

        // back 버튼: 첫 페이지면 비활성, 아니면 활성
        if (backButton != null)
            backButton.interactable = (idx != 0);

        // next 버튼: 다음 페이지가 "존재"하고, 다음 페이지에 보여줄 levelProgress가 "남아있으면" 활성
        // 페이지 크기(버튼 개수) 가정: 현재 페이지 버튼 수
        int pageSize = cur.Count;
        int shownMaxExclusive = (idx + 1) * pageSize; // 현재 페이지가 커버하는 마지막 전역 인덱스의 다음(미포함)

        bool hasNextPageObject = (idx + 1) < buttonsList.Count;
        bool hasMoreProgress =
            (levelProgresses != null) && (levelProgresses.Count > shownMaxExclusive);
        bool enableNext = hasNextPageObject && hasMoreProgress;

        if (nextButton != null)
            nextButton.interactable = enableNext;
    }

    public void PageBack()
    {
        pageIndex--;
        Page(pageIndex);
    }

    public void PageNext()
    {
        pageIndex++;
        Page(pageIndex);
    }

    void LoadLevel(LevelProgress progress)
    {
        if (progress == null || string.IsNullOrEmpty(progress.sceneName))
        {
            Debug.LogError("[LevelManager] 잘못된 LevelProgress");
            return;
        }

        // load cutscene if is 1-1
        if (progress.sceneName == "1-1")
        {
            SceneManager.LoadScene("GameStartCutScene", LoadSceneMode.Single);
        }
        else
        {
            SceneManager.LoadScene(progress.sceneName, LoadSceneMode.Single);
        }
    }

    static void EnsureDefaultIfMissing(string path)
    {
        if (File.Exists(path))
            return;
        var items = new List<LevelProgress>
        {
            // 1-1 ~ 1-5
            new LevelProgress
            {
                idx = 0,
                sceneName = "1-1",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 1,
                sceneName = "1-2",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 2,
                sceneName = "1-3",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 3,
                sceneName = "1-4",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 4,
                sceneName = "1-5",
                cleared = false,
            },
            // 2-1 ~ 2-5
            new LevelProgress
            {
                idx = 5,
                sceneName = "2-1",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 6,
                sceneName = "2-2",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 7,
                sceneName = "2-3",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 8,
                sceneName = "2-4",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 9,
                sceneName = "2-5",
                cleared = false,
            },
            // 3-1 ~ 3-5
            new LevelProgress
            {
                idx = 10,
                sceneName = "3-1",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 11,
                sceneName = "3-2",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 12,
                sceneName = "3-3",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 13,
                sceneName = "3-4",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 14,
                sceneName = "3-5",
                cleared = false,
            },
            // 4-1 ~ 4-5
            new LevelProgress
            {
                idx = 15,
                sceneName = "4-1",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 16,
                sceneName = "4-2",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 17,
                sceneName = "4-3",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 18,
                sceneName = "4-4",
                cleared = false,
            },
            new LevelProgress
            {
                idx = 19,
                sceneName = "4-5",
                cleared = false,
            },
        };

        SaveAll(path, items);
    }

    public static List<LevelProgress> LoadAll(string path)
    {
        var list = new List<LevelProgress>();
        if (!File.Exists(path))
            return list;

        using (var sr = new StreamReader(path))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;
                var obj = JsonUtility.FromJson<LevelProgress>(line);
                if (obj != null)
                    list.Add(obj);
            }
        }
        return list;
    }

    public static void SaveAll(string path, List<LevelProgress> items)
    {
        using (var sw = new StreamWriter(path, false))
        {
            foreach (var it in items)
                sw.WriteLine(JsonUtility.ToJson(it));
        }
    }
}

[Serializable]
public class LevelProgress
{
    public int idx;
    public string sceneName;
    public bool cleared;
}

// for jae, LevelProgression.jsonl file is located at
// c:\Users\Admin\AppData\LocalLow\DefaultCompany\EchoesOfLight
