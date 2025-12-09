using UnityEngine;
#if UNITY_VISUAL_EFFECT_GRAPH
using UnityEngine.VFX;
#endif

public class CallableInvisibleForce : MonoBehaviour, ICallable
{
    [Header("References")]
    public PlayerStatus playerStatus;
    public Rigidbody2D playerBodyNormal;
    public Rigidbody2D playerBodyVoid;

    [Header("Detection")]
    public float radius = 3f;
    public LayerMask playerMask;
    public bool requireLineOfSight = false;
    public LayerMask losBlockers;

    [Header("Force")]
    public float forceStrength = 10f;
    public bool continuousForce = true;
    public Vector2 pushDirection = Vector2.right;
    public Vector2 pullDirection = Vector2.left;
    public bool distanceFalloff = true;

    [Header("VFX")]
    public GameObject vfxObject;               
    public ParticleSystem vfxParticleSystem;  
#if UNITY_VISUAL_EFFECT_GRAPH
    public VisualEffect vfxGraph;            
#endif

    Rigidbody2D _lastActiveBody;
    bool _wasInside = false;

    [Header("Activation Control")]
    public bool forceEnabled = true;

    void Awake()
    {
        
        if (!vfxParticleSystem && vfxObject)
            vfxParticleSystem = vfxObject.GetComponentInChildren<ParticleSystem>(true);
#if UNITY_VISUAL_EFFECT_GRAPH
        if (!vfxGraph && vfxObject)
            vfxGraph = vfxObject.GetComponentInChildren<VisualEffect>(true);
#endif
        ApplyEnabledState();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        ApplyEnabledState();
    }
#endif

    void ApplyEnabledState()
    {
        if (vfxObject) vfxObject.SetActive(forceEnabled);

        if (vfxParticleSystem)
        {
            var emission = vfxParticleSystem.emission;
            emission.enabled = forceEnabled;

            if (forceEnabled)
            {
                if (!vfxParticleSystem.isPlaying)
                    vfxParticleSystem.Play(true);
            }
            else
            {
                vfxParticleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }

#if UNITY_VISUAL_EFFECT_GRAPH
        if (vfxGraph)
            vfxGraph.enabled = forceEnabled;
#endif
    }

    void FixedUpdate()
    {
        if (!forceEnabled) return;
        if (playerStatus == null) return;

        var activeBody = playerStatus.voidMode ? playerBodyVoid : playerBodyNormal;
        if (activeBody == null) return;
        _lastActiveBody = activeBody;

        var hit = Physics2D.OverlapCircle((Vector2)transform.position, radius, playerMask);
        bool inside = hit && (hit.attachedRigidbody == activeBody ||
                              hit.transform.IsChildOf(activeBody.transform));
        if (!inside) { _wasInside = false; return; }

        if (requireLineOfSight)
        {
            Vector2 from = transform.position;
            Vector2 to = activeBody.worldCenterOfMass;
            var hit2 = Physics2D.Raycast(from, (to - from).normalized, Vector2.Distance(from, to), losBlockers);
            if (hit2.collider) { _wasInside = false; return; }
        }

        Vector2 dir = playerStatus.voidMode ? pullDirection : pushDirection;
        if (dir.sqrMagnitude < 1e-6f) return;
        dir = dir.normalized;

        float d = Vector2.Distance(transform.position, activeBody.worldCenterOfMass);
        float scale = distanceFalloff ? Mathf.Clamp01(1f - (d / Mathf.Max(0.0001f, radius))) : 1f;

        if (continuousForce)
            activeBody.AddForce(dir * forceStrength * scale, ForceMode2D.Force);
        else if (!_wasInside)
            activeBody.AddForce(dir * forceStrength * scale, ForceMode2D.Impulse);

        _wasInside = true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, radius);
        Vector3 dir = (playerStatus != null && playerStatus.voidMode) ? (Vector3)pullDirection : (Vector3)pushDirection;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, dir.normalized * Mathf.Min(1.5f, radius * 0.6f));
    }

    public void OnCalled(string state)
    {
        if (state == "Activate")       forceEnabled = true;
        else if (state == "Deactivate") forceEnabled = false;
        else if (state == "Toggle")     forceEnabled = !forceEnabled;

        ApplyEnabledState(); 
    }
}
