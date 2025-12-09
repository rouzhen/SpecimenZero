using UnityEngine;
using UnityEngine.UI;

public class TermperatureUI : MonoBehaviour
{
    public PlayerStatus ps;

    private Image frozenEffect;
    private Image fireEffect;

    [SerializeField] private float fadeSpeed = 3f;

    void Awake()
    {
        frozenEffect = transform.Find("FrozenEffect").GetComponent<Image>();
        fireEffect = transform.Find("FireEffect").GetComponent<Image>();
    }

    void Update()
    {
        float t = ps.temperature;

        float fireTarget = 0f;
        float frozenTarget = 0f;

        if (t >= 0.1f)
        {
            fireTarget = Mathf.InverseLerp(0.1f, 1f, t) * 0.8f;
            frozenTarget = 0f;
        }
        else if (t <= -0.1f)
        {
            frozenTarget = Mathf.InverseLerp(-0.1f, -1f, t) * 0.8f;
            fireTarget = 0f;
        }

        Color fireC = fireEffect.color;
        fireC.a = Mathf.Lerp(fireC.a, fireTarget, Time.deltaTime * fadeSpeed);
        fireEffect.color = fireC;

        Color frozenC = frozenEffect.color;
        frozenC.a = Mathf.Lerp(frozenC.a, frozenTarget, Time.deltaTime * fadeSpeed);
        frozenEffect.color = frozenC;
    }
}
