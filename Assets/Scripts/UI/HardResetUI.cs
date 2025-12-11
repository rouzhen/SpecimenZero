using System.IO;
using UnityEngine;

public class HardResetUI : MonoBehaviour
{
    public SimpleGameEvent onMainMenu;

    void Awake()
    {
        OnHardResetUIDisabled();
    }

    public void OnHardResetUIEnabled()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(true);
        }
    }

    public void OnHardResetUIDisabled()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }

    public void OnHardReset()
    {
        string deathCounterPath = Path.Combine(Application.persistentDataPath, "death_counter.json");
        string levelProgressionPath = Path.Combine(Application.persistentDataPath, "LevelProgression.jsonl");

        if (File.Exists(deathCounterPath))
        {
            File.Delete(deathCounterPath);
        }

        if (File.Exists(levelProgressionPath))
        {
            File.Delete(levelProgressionPath);
        }

        if (onMainMenu != null)
        {
            onMainMenu.Raise();
        }
    }
}
