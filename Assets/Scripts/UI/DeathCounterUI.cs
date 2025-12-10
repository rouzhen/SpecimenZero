using UnityEngine;
using TMPro;

public class DeathCounterUI : MonoBehaviour
{
    public GameConstants gameConstants;
    private TextMeshProUGUI tmp;

    void Awake()
    {
        tmp = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        UpdateUI();
    }

    public void OnDeathCountUIUpdate()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        int count = gameConstants.DeathCounter;
        tmp.text = $"x {count}";
    }
}
