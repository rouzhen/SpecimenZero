using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelTracker : MonoBehaviour
{
    TMP_Text tmp;

    void Awake()
    {
        tmp = GetComponent<TMP_Text>();
        if (tmp == null) return;

        string sceneName = SceneManager.GetActiveScene().name;
        string formatted = sceneName.Replace("-", " - ");

        tmp.text = formatted;
    }
}
