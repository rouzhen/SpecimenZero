using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FullScreenHeatController : MonoBehaviour
{
    [Header("Player Status")]
    [SerializeField] private PlayerStatus _playerStatus; // temperature: [-1, 1]

    [Header("Heat Effect")]
    [SerializeField] private ScriptableRendererFeature _heatFeature;
    [SerializeField] private Material _heatMaterial;
    [SerializeField] private float _maxHeatVoronoiIntensity = 1f;
    [SerializeField] private float _maxHeatVignetteIntensity = 1f;

    [Header("Frost Effect")]
    [SerializeField] private ScriptableRendererFeature _frostFeature;
    [SerializeField] private Material _frostMaterial;
    [SerializeField] private float _maxFrostIntensity = 1f;

    [Header("General Settings")]
    [SerializeField] private float _deadZone = 0.05f; // 온도 0 근처에서 효과 꺼지는 구간

    // Heat shader IDs
    private int _heatVoronoiID = Shader.PropertyToID("_VoronoiIntensity");
    private int _heatVignetteID = Shader.PropertyToID("_VignetteIntensity");

    // Frost shader IDs (필요에 맞게 프로퍼티명 맞춰서 사용)
    private int _frostIntensityID = Shader.PropertyToID("_Vignetteintensity");

    private void Start()
    {
        if (_heatFeature != null) _heatFeature.SetActive(false);
        if (_frostFeature != null) _frostFeature.SetActive(false);

        if (_heatMaterial != null)
        {
            _heatMaterial.SetFloat(_heatVoronoiID, 0f);
            _heatMaterial.SetFloat(_heatVignetteID, 0f);
        }

        if (_frostMaterial != null)
        {
            _frostMaterial.SetFloat(_frostIntensityID, 0f);
        }
    }

    private void Update()
    {
        if (_playerStatus == null) return;

        float t = Mathf.Clamp(_playerStatus.temperature, -1f, 1f);

        // dead zone 처리
        if (Mathf.Abs(t) < _deadZone)
        {
            ApplyHeat(0f);
            ApplyFrost(0f);
            return;
        }

        // 양수 → Heat, 음수 → Frost
        if (t > 0f)
        {
            float heatFactor = Mathf.InverseLerp(_deadZone, 1f, t);
            float easedHeat = Mathf.Sqrt(heatFactor);
            ApplyHeat(easedHeat);
            ApplyFrost(0f);
        }
        else // t < 0
        {
            float frostFactor = Mathf.InverseLerp(-_deadZone, -1f, t); // -deadZone~-1 → 0~1
            // float easedFrost = Mathf.Sqrt(frostFactor);
            ApplyFrost(frostFactor);
            ApplyHeat(0f);
        }
    }

    private void ApplyHeat(float factor01)
    {
        if (_heatMaterial == null || _heatFeature == null) return;

        float voronoi = factor01 * _maxHeatVoronoiIntensity;
        float vignette = factor01 * _maxHeatVignetteIntensity;

        _heatMaterial.SetFloat(_heatVoronoiID, voronoi);
        _heatMaterial.SetFloat(_heatVignetteID, vignette);

        bool enable = factor01 > 0.001f;
        _heatFeature.SetActive(enable);
    }

    private void ApplyFrost(float factor01)
    {
        if (_frostMaterial == null || _frostFeature == null) return;

        float intensity = factor01 * _maxFrostIntensity;
        _frostMaterial.SetFloat(_frostIntensityID, intensity);

        bool enable = factor01 > 0.001f;
        _frostFeature.SetActive(enable);
    }
}
