using UnityEngine;

public class AppearAfterNSec : MonoBehaviour
{
    public float waitTime = 2f;
    public float duration = 1f;

    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        var c = sr.color;
        c.a = 0f;
        sr.color = c;
    }

    private void OnEnable()
    {
        StartCoroutine(FadeInRoutine());
    }

    private System.Collections.IEnumerator FadeInRoutine()
    {
        yield return new WaitForSeconds(waitTime);

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;

            float alpha = Mathf.Clamp01(t / duration);

            var c = sr.color;
            c.a = alpha;
            sr.color = c;

            yield return null;
        }
    }
}
