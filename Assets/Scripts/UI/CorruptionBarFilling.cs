using UnityEngine;
using UnityEngine.UI;

public class CorruptionBarFilling : MonoBehaviour
{
    private Image fillImage;
    void Awake()
    {
        fillImage = gameObject.GetComponent<Image>();
    }

    public void UpdateBar(float v)
    {
        fillImage.fillAmount = Mathf.Clamp01(v);
    }
}
