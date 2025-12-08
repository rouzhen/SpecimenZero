using System.Collections;
using UnityEngine;

public class DissolveVFX : MonoBehaviour
{
    [SerializeField] private float _dissolveTime = 0.75f;

    private SpriteRenderer _spriteRenderer;
    private Material _material;   

    private int _dissolveAmount = Shader.PropertyToID("_DissolveAmount");
    private int _verticalDissolveAmount = Shader.PropertyToID("_VerticalDissolve");

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _material = _spriteRenderer.material; 
    }

    private IEnumerator Vanish(bool useDissolve, bool useVerticalDissolve)
    {
        float elapsedTime = 0f;

        while (elapsedTime < _dissolveTime)
        {
            elapsedTime += Time.deltaTime; 

            float lerpedValue = elapsedTime / _dissolveTime;
            float dissolve = Mathf.Lerp(0f, 1.1f, lerpedValue);
            float dissolveV = Mathf.Lerp(0f, 1.1f, lerpedValue);

            if (useDissolve)
                _material.SetFloat(_dissolveAmount, dissolve); 

            if (useVerticalDissolve)
                _material.SetFloat(_verticalDissolveAmount, dissolveV); 

            yield return null;
        }
    }

    private IEnumerator Appear(bool useDissolve, bool useVerticalDissolve)
    {
        float elapsedTime = 0f;

        while (elapsedTime < _dissolveTime)
        {
            elapsedTime += Time.deltaTime;

            float lerpedValue = elapsedTime / _dissolveTime;
            float dissolve = Mathf.Lerp(1.1f, 0f, lerpedValue);
            float dissolveV = Mathf.Lerp(1.1f, 0f, lerpedValue);

            if (useDissolve)
                _material.SetFloat(_dissolveAmount, dissolve);

            if (useVerticalDissolve)
                _material.SetFloat(_verticalDissolveAmount, dissolveV);

            yield return null;
        }
    }
}
