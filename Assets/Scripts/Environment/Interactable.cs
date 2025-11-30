using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
    // Inspector에서 함수들을 드래그해서 넣는 리스트
    public UnityEvent onInteract;

    public void Interact()
    {
        // Inspector에 넣은 함수들을 순서대로 실행
        onInteract.Invoke();
    }
}
