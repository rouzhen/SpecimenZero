using System.Collections;
using TMPro;
using UnityEngine;

public class ShowTextOnTrigger : MonoBehaviour
{
    public TMP_Text textToShow; // Assign in Inspector (UI or world TMP)
    public string playerTag = "Player"; // Tag your player
    public bool oneShot = true;
    public float fadeDuration = 1f;
    public PlayerStatus playerStatus;

    bool hasShown = false;

    void Awake()
    {
        // set all to false
        textToShow.gameObject.SetActive(false);
    }

    void Update()
    {
        //x-axis of player from player status SO
        if (5 > playerStatus.x && playerStatus.x > 0)
        {
            // start fade-in coroutine which will enable the object and lerp alpha
            hasShown = true;
            StartCoroutine(FadeInCoroutine());
        }
        else
        {
            hasShown = false;
            textToShow.gameObject.SetActive(false);
        }
    }

    IEnumerator FadeInCoroutine()
    {
        // make sure the object is active so we can change its color
        textToShow.gameObject.SetActive(true);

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
