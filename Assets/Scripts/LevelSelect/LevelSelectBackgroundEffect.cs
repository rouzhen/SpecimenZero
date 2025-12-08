using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class LevelSelectBackgroundEffect : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Tilemap[] tilemaps;

    [Header("Behavior")]
    [SerializeField] private float changeInterval = 4f;
    [SerializeField] private float lerpSpeed = 0.6f;

    [Header("Color Space (HSV 추천)")]
    [SerializeField] private bool useHSV = true;
    [SerializeField] private Vector2 hueRange = new Vector2(0f, 1f);
    [SerializeField] private Vector2 satRange = new Vector2(0.35f, 0.9f);
    [SerializeField] private Vector2 valRange = new Vector2(0.6f, 1f);

    // 내부 상태
    private Color[] current;
    private Color[] target;

    private void Awake()
    {
        if (tilemaps == null || tilemaps.Length == 0)
        {
            tilemaps = GetComponentsInChildren<Tilemap>(includeInactive: true);
        }
    }

    private void Start()
    {
        if (tilemaps == null || tilemaps.Length == 0) return;

        int n = tilemaps.Length;
        current = new Color[n];
        target = new Color[n];

        for (int i = 0; i < n; i++)
        {
            current[i] = tilemaps[i].color;
            target[i] = RandomColor();
        }

        StartCoroutine(PickTargetsLoop());
    }

    private void Update()
    {
        if (tilemaps == null || tilemaps.Length == 0) return;

        // 목표색으로 서서히 보간
        for (int i = 0; i < tilemaps.Length; i++)
        {
            // t는 deltaTime * 속도이므로 프레임 독립적으로 부드럽게 진행
            float t = 1f - Mathf.Exp(-lerpSpeed * Time.deltaTime); // 부드러운 지수 보간
            current[i] = Color.Lerp(current[i], target[i], t);
            tilemaps[i].color = current[i];
        }
    }

    private IEnumerator PickTargetsLoop()
    {
        var wait = new WaitForSeconds(changeInterval);
        while (true)
        {
            // 새 목표색 뽑기
            for (int i = 0; i < tilemaps.Length; i++)
                target[i] = RandomColor();

            yield return wait;
        }
    }

    private Color RandomColor()
    {
        if (useHSV)
        {
            float h = Random.Range(hueRange.x, hueRange.y);
            float s = Random.Range(satRange.x, satRange.y);
            float v = Random.Range(valRange.x, valRange.y);
            return Color.HSVToRGB(h, s, v);
        }
        else
        {
            // RGB 랜덤 (약간 파스텔 느낌 주고 싶다면 범위를 좁혀도 됨)
            return new Color(
                Random.Range(0.3f, 1f),
                Random.Range(0.3f, 1f),
                Random.Range(0.3f, 1f),
                1f
            );
        }
    }
}
