using UnityEngine;

public class VoidEffects : MonoBehaviour
{
    private VoidMovement vm;

    void Awake()
    {
        vm = GetComponent<VoidMovement>();
    }

    void Update()
    {
        if (vm.temperature < -0.05)
        {
            // frozen effect transparency 조정
        }
        if (vm.temperature > 0.05)
        {
            // 카메라 흔들기
        }
    }
}
