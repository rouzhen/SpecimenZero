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
        if (saturationVolume != null) volume = saturationVolume.GetComponent<Volume>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Echo"))
        {
            cd.enabled = false;
            am.SetTrigger("disappear");
            playerStatus.MemoryCollection++;       // Add 1 to playerStatus.MemoryCollection
            if (saturationVolume != null)
            {
                StartCoroutine(SaturationFade()); // Corutine Start
            }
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

        // 현재 채도 값에서 시작
        float start = colorAdjust.saturation.value;

        // 지금까지 먹은 메모리 샤드 비율 (0.0 ~ 1.0)
        float fraction = Mathf.Clamp01(
            playerStatus.MemoryCollection / (float)gameConstants.NumberOfMemoryShards
        );

        Debug.Log($"Target Saturation: {playerStatus.MemoryCollection} / {gameConstants.NumberOfMemoryShards} = {fraction}");

        // InitialSaturation(예: -100) → 0 사이를 샤드 개수에 맞춰 쪼개서
        // 이번에 도달해야 할 목표 채도값 계산
        float end = Mathf.Lerp(gameConstants.InitialSaturation, 0f, fraction);

        float duration = 1.5f;
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Lerp(start, end, t / duration);
            colorAdjust.saturation.overrideState = true;
            colorAdjust.saturation.value = lerp;
            yield return null;
        }

        colorAdjust.saturation.overrideState = true;
        colorAdjust.saturation.value = end;
    }

}
