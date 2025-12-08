using UnityEngine;

public class VoidEffects : MonoBehaviour
{
    public PlayerStatus ps;

    void Update()
    {
        if (ps.temperature < -0.05)
        {
            // frozen effect transparency 조정
        }
        if (ps.temperature > 0.05)
        {
            // 카메라 흔들기
        }
    }
}
