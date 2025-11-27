using UnityEngine;
public class ParticleController : MonoBehaviour
{
    public GameConstants gameConstants;
    [SerializeField] private ParticleSystem movementParticle;

    [Range(0,10)]
    [SerializeField] int occurAfterVelocity;

    [Range(0,0.2f)]
    [SerializeField] float dustFormationPeriod;

    [SerializeField] Rigidbody2D playerRb;
    float counter;
    bool isOnGround;

    [SerializeField] ParticleSystem fallParticle;

    private void Update()
    {
        counter += Time.deltaTime;
        if (Mathf.Abs(playerRb.linearVelocity.x) > occurAfterVelocity)
        {
            if (counter >= dustFormationPeriod)
            {
                movementParticle.Emit(1);
                counter = 0;
            }
        }
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        {
            fallParticle.Emit(1);
            Debug.Log("Hit Ground (layer mask)");
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        {
            Debug.Log("Hit Ground (layer mask)");
        }
    }
}