using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    [SerializeField]
    Transform gridParent;

    [SerializeField]
    string jsonlFileName = "LevelProgression.jsonl";

    List<LevelProgress> levelProgresses;

    void Awake()
    {
        if (gridParent == null)
        {
            Debug.LogError("[LevelManager] gridParent가 비어있음");
            return;
        }

        var path = Path.Combine(Application.persistentDataPath, jsonlFileName);
        EnsureDefaultIfMissing(path);

        levelProgresses = LoadAll(path);

        var buttons = gridParent.GetComponentsInChildren<Button>(true);
        int n = Mathf.Min(buttons.Length, levelProgresses.Count);

        bool prevCleared = true;
        for (int i = 0; i < n; i++)
        {
            var btn = buttons[i];
            var progress = levelProgresses[i];

            bool opened = prevCleared || progress.cleared;
            btn.interactable = opened;

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => LoadLevel(progress));

            prevCleared = progress.cleared;
        }

        for (int i = n; i < buttons.Length; i++)
            buttons[i].interactable = false;
    }

    void Start()
    {
        Debug.Log("Save path: " + Application.persistentDataPath);
        var path = System.IO.Path.Combine(Application.persistentDataPath, "LevelProgression.jsonl");
        Debug.Log("File path: " + path);
    }

    void LoadLevel(LevelProgress progress)
    {
        if (progress == null || string.IsNullOrEmpty(progress.sceneName))
        {
            Debug.LogError("[LevelManager] 잘못된 LevelProgress");
            return;
        }
        SceneManager.LoadScene(progress.sceneName, LoadSceneMode.Single);
    }

    static void EnsureDefaultIfMissing(string path)
    {
        if (File.Exists(path))
            return;
        var items = new List<LevelProgress>
        {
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
