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
        if (isOnGround && Mathf.Abs(playerRb.linearVelocity.x) > occurAfterVelocity)
        {
            if (counter >= dustFormationPeriod)
            {
                movementParticle.Play();
                counter = 0;
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
    if ((gameConstants.groundLayer & (1 << collision.gameObject.layer)) != 0)
        {
            fallParticle.Play();
            isOnGround = true;
            Debug.Log("Hit Ground (layer mask)");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
    if ((gameConstants.groundLayer & (1 << collision.gameObject.layer)) != 0)
        {
            isOnGround = false;
            Debug.Log("Hit Ground (layer mask)");
        }
    }
}
