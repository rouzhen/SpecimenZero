using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FullScreenFrostController : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Drag your FrostFullScreen Renderer Feature here")]
    [SerializeField] private ScriptableRendererFeature _fullScreenFrostFeature;

    [Header("Trigger Settings")]
    public string targetTag = "Frozen"; // Checks for "Frozen" tag
    public LayerMask targetLayer;       // Checks for specific layer

    private void Start()
    {
        // Start with the effect OFF 
        if (_fullScreenFrostFeature != null)
            _fullScreenFrostFeature.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // If we hit a Frozen zone, turn ON
        if (IsValidTrigger(other))
        {
            if (_fullScreenFrostFeature != null)
                _fullScreenFrostFeature.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // If we leave the zone, turn OFF
        if (IsValidTrigger(other))
        {
            if (_fullScreenFrostFeature != null)
                _fullScreenFrostFeature.SetActive(false);
        }
    }

    // Checks if the object has the right Tag AND the right Layer
    private bool IsValidTrigger(Collider2D other)
    {
        bool hasTag = other.CompareTag(targetTag);
        bool hasLayer = (targetLayer.value & (1 << other.gameObject.layer)) > 0;
        return hasTag && hasLayer;
    }

    // Safety: Turn off when game stops so it doesn't get stuck in your Editor
    private void OnApplicationQuit()
    {
        if (_fullScreenFrostFeature != null)
            _fullScreenFrostFeature.SetActive(false);
    }
}