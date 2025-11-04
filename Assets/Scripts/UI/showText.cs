using System.Collections;
using TMPro;
using UnityEngine;

public class ShowTextOnTrigger : MonoBehaviour
{
    public TMP_Text textToShow;
    public string playerTag = "Player"; // Tag your player
    public bool oneShot = true;
    public float fadeDuration = 1f;
    public PlayerStatus playerStatus;

    bool hasShown = false;
    public float xThreshold = 0f; // set in Inspector when using X
    public float yThreshold = 0f; // set in Inspector when using Y

    void Awake()
    {
        // set all to false
        if (textToShow != null)
        {
            Color cc = textToShow.color;
            cc.a = 0f;
            textToShow.color = cc;
        }
    }

    void Update()
    {
        //x-axis of player from player status SO
        if (playerStatus.x >= xThreshold && playerStatus.y >= yThreshold && hasShown == false)
        {
            hasShown = true;
            StartCoroutine(FadeInCoroutine());
        }
    }

    IEnumerator FadeInCoroutine()
    {

        Color c = textToShow.color;
        c.a = 0f;
        textToShow.color = c;

        float t = 0f;
        // avoid division by zero
        float duration = Mathf.Max(0.0001f, fadeDuration);

        while (t < duration)
        {
            t += Time.deltaTime;
            float alpha = Mathf.Clamp01(t / duration);
            c.a = alpha;
            textToShow.color = c;
            yield return null;
        }

        // ensure final alpha is 1
        c.a = 1f;
        textToShow.color = c;
    }
}
