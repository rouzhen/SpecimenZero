using UnityEngine;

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

    Rigidbody2D _lastActiveBody;
    bool _wasInside = false;

    [Header("Button Control")]
    public bool forceEnabled = true;

    void FixedUpdate()
    {
        if (!forceEnabled) return;
        
        if (playerStatus == null) return;

        var activeBody = playerStatus.voidMode ? playerBodyVoid : playerBodyNormal;
        if (activeBody == null) return;
        _lastActiveBody = activeBody;

        // Detect the player by layer within radius
        var hit = Physics2D.OverlapCircle((Vector2)transform.position, radius, playerMask);
        bool inside = hit && (hit.attachedRigidbody == activeBody ||
                              hit.transform.IsChildOf(activeBody.transform));

        if (!inside)
        {
            _wasInside = false;
            return;
        }

        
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
        {
            activeBody.AddForce(dir * forceStrength * scale, ForceMode2D.Force);
        }
        else
        {
            if (!_wasInside) 
                activeBody.AddForce(dir * forceStrength * scale, ForceMode2D.Impulse);
        }

        _wasInside = true;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.2f, 0.9f, 1f, 0.35f);
        Gizmos.DrawWireSphere(transform.position, radius);
        // draw direction arrow
        Vector3 dir = (playerStatus != null && playerStatus.voidMode) ? (Vector3)pullDirection : (Vector3)pushDirection;
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, dir.normalized * Mathf.Min(1.5f, radius * 0.6f));
    }

    public void OnCalled(string state)
    {
        if (state == "Activate")
        {
            forceEnabled = true;
        }
        else if (state == "Deactivate")
        {
            forceEnabled = false;
        }
        else if (state == "Toggle")
        {
            forceEnabled = !forceEnabled;
        }
    }
}
