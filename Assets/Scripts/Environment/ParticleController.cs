public class ParticleController : MonoBehaviour
{
    [SerializeField] private ParticleSystem movementParticle;

    [Range(0,10)]
    [SerializeField] int occurAfterVelocity;

    [Range(0,0.2f)]
    [SerializeField] float dustFormationPeriod;

    [SerializeField] Rigidbody2D playerRb;
    float counter;

    private void Update()
    {
        counter += Time.deltaTime;
        if (Mathf.Abs(playerRb.velocity.x) > occurAfterVelocity)
        {
            if (counter >= dustFormationPeriod)
            {
                movementParticle.Play();
                counter = 0;
            }
        }
    }
}