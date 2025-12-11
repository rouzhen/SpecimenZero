using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FullScreenHeatController : MonoBehaviour
{
    [Header("Transition Settings")]
    [SerializeField] private float _fadeTime = 0.5f;

    [Header("References")]
    [SerializeField] private ScriptableRendererFeature _fullScreenHeatFeature;
    [SerializeField] private Material _material;

    [Header("Trigger Settings")]
    [Tooltip("The Tag to check for (e.g., Heated)")]
    public string targetTag = "Heated";

    [Tooltip("The Layer to check for (e.g., AbstractObject)")]
    public LayerMask targetLayer;

    [Header("Intensity Settings")]
    [SerializeField] private float _maxVoronoiIntensity = 1f;
    [SerializeField] private float _maxVignetteIntensity = 1f;

    // Shader IDs
    private int _voronoiID = Shader.PropertyToID("_VoronoiIntensity"); 
    private int _vignetteID = Shader.PropertyToID("_VignetteIntensity");

    private Coroutine _currentFadeRoutine;

    private void Start()
    {
        if (_fullScreenHeatFeature != null)
            _fullScreenHeatFeature.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (IsValidTrigger(other))
        {
            if (_currentFadeRoutine != null) StopCoroutine(_currentFadeRoutine);
            _currentFadeRoutine = StartCoroutine(FadeEffect(true));
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {

        if (IsValidTrigger(other))
        {
            if (_currentFadeRoutine != null) StopCoroutine(_currentFadeRoutine);
            _currentFadeRoutine = StartCoroutine(FadeEffect(false));
        }
    }


    private bool IsValidTrigger(Collider2D other)
    {
        // 1. Check Tag
        bool hasTag = other.CompareTag(targetTag);

        // 2. Check Layer (Bitwise math to check if the object's layer is inside our LayerMask)
        bool hasLayer = (targetLayer.value & (1 << other.gameObject.layer)) > 0;

        return hasTag && hasLayer;
    }

    private IEnumerator FadeEffect(bool fadeIn)
    {
        float startVoronoi = _material.GetFloat(_voronoiID);
        float startVignette = _material.GetFloat(_vignetteID);

        float targetVoronoi = fadeIn ? _maxVoronoiIntensity : 0f;
        float targetVignette = fadeIn ? _maxVignetteIntensity : 0f;

        if (fadeIn && _fullScreenHeatFeature != null)
            _fullScreenHeatFeature.SetActive(true);

        float elapsedTime = 0f;
        while (elapsedTime < _fadeTime)
        {
            elapsedTime += Time.deltaTime;
            float percent = elapsedTime / _fadeTime;

            float newVoronoi = Mathf.Lerp(startVoronoi, targetVoronoi, percent);
            float newVignette = Mathf.Lerp(startVignette, targetVignette, percent);

            _material.SetFloat(_voronoiID, newVoronoi);
            _material.SetFloat(_vignetteID, newVignette);

            yield return null;
        }

        _material.SetFloat(_voronoiID, targetVoronoi);
        _material.SetFloat(_vignetteID, targetVignette);

        if (!fadeIn && _fullScreenHeatFeature != null)
            _fullScreenHeatFeature.SetActive(false);
    }
}