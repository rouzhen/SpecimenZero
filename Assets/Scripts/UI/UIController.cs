using UnityEngine;

public class UIController : MonoBehaviour
{
    void Awake()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(false);
    }

    public void OnEnableUI()
    {
        foreach (Transform child in transform)
            child.gameObject.SetActive(true);
    }
}
