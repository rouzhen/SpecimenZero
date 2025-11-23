using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MemoryShard : MonoBehaviour
{
    public GameObject darkFog;
    public GameObject saturationVolume; // Volume - Color Adjustments에서 바꾸기
    public PlayerStatus playerStatus;
    public GameConstants gameConstants;

    Collider2D cd;
    Animator am;
    Volume volume;

    void Start()
    {
        cd = gameObject.GetComponent<Collider2D>();
        am = gameObject.GetComponent<Animator>();
        volume = saturationVolume.GetComponent<Volume>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Void"))
        {
            // Corutine Start
            StartCoroutine(SaturationFade());
            cd.enabled = false;
            am.SetTrigger("Disappear");
            playerStatus.MemoryCollection++;       // -> Also, add 1 to playerStatus.MemoryCollection
            gameConstants.onMemoryTouched.Raise(); // -> EnvironmentSounds.PlayMemoryTouchedSFX()
            gameConstants.onFogOff.Raise();
            if (darkFog.activeSelf) darkFog.GetComponent<DarkFog>().VanishFog();
        }
    }

    public void DeactivateMemoryShard() // <-- will be called at the ending frame of animation
    {
        gameObject.SetActive(false);
    }

    // volume에서 컬러어쩌고? 들어가서 satruation 3초에 걸쳐서 0까지 올리기
    IEnumerator SaturationFade()
    {
        if (!volume.profile.TryGet<ColorAdjustments>(out var colorAdjust))
            yield break;

        float start = colorAdjust.saturation.value;
        float end = 0f;
        float duration = 1.5f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Lerp(start, end, t / duration);
            colorAdjust.saturation.Override(lerp);
            yield return null;
        }

        colorAdjust.saturation.Override(end);
    }
}
