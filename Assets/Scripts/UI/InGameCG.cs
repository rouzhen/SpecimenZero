using UnityEngine;
using UnityEngine.UI;

public class InGameCG : MonoBehaviour
{
    private Image img;

    private void Awake()
    {
        img = GetComponent<Image>();
        DisableCG();
    }

    public void EnableCG(Sprite image)
    {
        Debug.Log("씨발");
        img.sprite = image;
        img.preserveAspect = true;
        img.enabled = true;
    }

    public void DisableCG()
    {
        img.enabled = false;
    }
}
