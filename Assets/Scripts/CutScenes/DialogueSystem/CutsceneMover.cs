using System.Collections;
using UnityEngine;

public class CutsceneMover : MonoBehaviour
{
    [Header("Auto Move Settings")]
    public bool moveOnAwake = false;
    public bool moveOnClick = false;
    public Transform autoMoveTarget;

    void Awake()
    {
        if (moveOnAwake)
        {
            Debug.Log("[CutsceneMover] Auto simple move on Awake");
            if (moveCoroutine != null) StopCoroutine(moveCoroutine);
            // For now, ignore target and run simple move so we can see it
            moveCoroutine = StartCoroutine(SimpleMoveRightRoutine());
        }
    }

    void Update()
    {
        if (moveOnClick && autoMoveTarget != null && Input.GetMouseButtonDown(0))
        {
            Debug.Log($"[CutsceneMover] Auto move on Click to {autoMoveTarget.position}");
            MoveTo(autoMoveTarget);
            moveOnClick = false; // Prevent repeated moves
        }
    }
    [Tooltip("Speed of movement. For UI (Pixels), try 500. For World (Units), try 5.")]
    public float moveSpeed = 500f;

    private Coroutine moveCoroutine;

    /// <summary>
    /// Moves this object to the position of the target Transform.
    /// Call this from a DialogueNode's EnterFunction.
    /// </summary>
    /// <param name="target">The destination transform (e.g. an empty GameObject placed at the destination)</param>
    public void MoveTo(Transform target)
    {
        // For debugging: always run simple move regardless of target
        Debug.Log($"[CutsceneMover] SIMPLE MoveTo called on {gameObject.name}");
        gameObject.SetActive(true);

        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(SimpleMoveRightRoutine());
    }

    /// <summary>
    /// Instantly teleports this object to the target Transform.
    /// Useful for setting the starting position.
    /// </summary>
    /// <param name="target">The destination transform</param>
    public void TeleportTo(Transform target)
    {
        if (target == null) return;
        Debug.Log($"[CutsceneMover] TeleportTo called on {gameObject.name} to {target.position}");
        gameObject.SetActive(true);

        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        var rectTransform = GetComponent<RectTransform>();
        var targetRect = target.GetComponent<RectTransform>();
        if (rectTransform != null && targetRect != null)
        {
            rectTransform.anchoredPosition = targetRect.anchoredPosition;
            Debug.Log($"[CutsceneMover] Teleported UI (RectTransform) to {rectTransform.anchoredPosition}");
        }
        else
        {
            transform.position = target.position;
        }
    }

    private IEnumerator SimpleMoveRightRoutine()
    {
        Debug.Log($"[CutsceneMover] SIMPLE MoveRoutine started for {gameObject.name}");

        var rectTransform = GetComponent<RectTransform>();

        float duration = 2f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (rectTransform != null)
            {
                rectTransform.anchoredPosition += new Vector2(moveSpeed * Time.unscaledDeltaTime, 0f);
                Debug.Log($"[CutsceneMover] SIMPLE moving RectTransform to {rectTransform.anchoredPosition}");
            }
            else
            {
                transform.position += new Vector3(moveSpeed * Time.unscaledDeltaTime, 0f, 0f);
                Debug.Log($"[CutsceneMover] SIMPLE moving Transform to {transform.position}");
            }

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        moveCoroutine = null;
        Debug.Log($"[CutsceneMover] SIMPLE MoveRoutine finished for {gameObject.name}");
    }
}
