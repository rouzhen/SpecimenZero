using UnityEngine;

public class CallableToggleWall : MonoBehaviour, ICallable
{
    [Header("What to toggle")]
    [Tooltip("Leave empty to auto-grab on this GameObject + children")]
    public Collider2D[] colliders;
    public Renderer[] renderers;          // SpriteRenderer or MeshRenderer
    public GameObject[] extraObjects;     // e.g., VFX/particles to hide

    [Header("Behavior")]
    public bool disableOnActivate = true; // if true: "Activate" => disable wall
    public bool enableOnDeactivate = true;

    void Awake()
    {
    
        if (colliders == null || colliders.Length == 0)
            colliders = GetComponentsInChildren<Collider2D>(includeInactive: true);
        if (renderers == null || renderers.Length == 0)
            renderers = GetComponentsInChildren<Renderer>(includeInactive: true);
    }

    public void OnCalled(string state)
    {
        if (state == "Activate" && disableOnActivate)
        {
            SetWallEnabled(false);
        }
        else if (state == "Deactivate" && enableOnDeactivate)
        {
            SetWallEnabled(true);
        }
        else if (state == "Toggle")
        {
            bool anyVisible = IsEnabled();
            SetWallEnabled(!anyVisible);
        }
    }

    bool IsEnabled()
    {
        foreach (var c in colliders) if (c && c.enabled) return true;
        return false;
    }

    void SetWallEnabled(bool enabled)
    {
        // Colliders
        foreach (var c in colliders)
            if (c) c.enabled = enabled;

        // Visuals
        foreach (var r in renderers)
            if (r) r.enabled = enabled;

        // Extras
        foreach (var go in extraObjects)
            if (go) go.SetActive(enabled);
    }
}
