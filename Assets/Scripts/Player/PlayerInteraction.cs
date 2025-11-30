using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public GameConstants gameConstants;
    public PlayerStatus playerStatus;

    bool facingRight = true;
    Rigidbody2D rb;

    void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 플레이어 스프라이트 방향으로 결정하거나,
        // velocity.x로 방향 판단
        if (rb.linearVelocity.x > 0.01f) facingRight = true;
        else if (rb.linearVelocity.x < -0.01f) facingRight = false;
    }

    public void Interact()
    {
        // 사용할 레이어 선택
        LayerMask mask;
        if (playerStatus.voidMode)
            mask = gameConstants.abstractLayer; // void는 abstract만 보임
        else
            mask = gameConstants.physicalLayer; // echo는 physical만 보임


        // 바라보는 방향에 따라 박스 위치 결정
        Vector2 boxCenter = (Vector2)transform.position
            + (facingRight ? Vector2.right : Vector2.left) * gameConstants.InteractBoxOffset;

        Vector2 boxSize = gameConstants.InteractBoxSize;

        // 대상 감지 (Trigger 포함)
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            boxCenter,
            boxSize,
            0f,
            mask
        );

        // 차례대로 Interactable 호출
        foreach (var hit in hits)
        {
            var interactable = hit.GetComponent<Interactable>();
            if (interactable == null) continue;

            interactable.Interact();
        }
    }

    // Scene에서 Interaction 박스 시각화
    void OnDrawGizmosSelected()
    {
        if (gameConstants == null) return;

        Gizmos.color = Color.yellow;

        Vector2 boxCenter = (Vector2)transform.position
            + (facingRight ? Vector2.right : Vector2.left) * gameConstants.InteractBoxOffset;

        Gizmos.DrawWireCube(boxCenter, gameConstants.InteractBoxSize);
    }
}
