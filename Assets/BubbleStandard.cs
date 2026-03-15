using UnityEngine;

public class BubbleStandard : MonoBehaviour
{
    public float airTurbulenceStrength = 1f; // Strength of random turbulence forces
    public float airResistance = 0.95f; // Rate at which the bubble slows down (closer to 1 = slower decay)
    [SerializeField]
    protected float bounceStrength = 2f;
    [SerializeField]
    protected float maxBounceForce = 50f;
    [SerializeField]
    protected float velocityLimit = 50f;
    public GameObject popEffect; // Optional particle effect for popping

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        ApplyAirTurbulence();
        ApplyAirResistance();
    }

    void ApplyAirTurbulence()
    {
        // Generate a small random force to simulate turbulence
        Vector2 randomForce = new Vector2(
            Random.Range(-1f, 1f) * airTurbulenceStrength,
            Random.Range(-1f, 1f) * airTurbulenceStrength
        );
        rb.AddForce(randomForce, ForceMode2D.Force);
    }

    void ApplyAirResistance()
    {
        // Reduce the bubble's velocity over time to simulate air resistance
        rb.velocity *= airResistance;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PopBubble(collision);
        }
    }

    void PopBubble(Collision2D collision)
    {
        // Play pop effect if assigned
        if (popEffect != null)
        {
            DoPopEffect();
        }

        // Calculate the bounce direction
        Vector2 collisionNormal = collision.contacts[0].normal; // Get the collision surface normal
        Vector2 bounceDirection = Vector2.Reflect(collision.relativeVelocity, collisionNormal).normalized;

        // Apply a bounce force to the player
        Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
        Debug.Log("playerRb.velocity.magnitude " + playerRb.velocity.magnitude);
        Debug.Log("collisionNormal " + collisionNormal);
        
        if (playerRb != null && playerRb.velocity.magnitude <= velocityLimit)
        {
            // Apply bounce force with a cap to avoid excessive force
            float bounceForce = Mathf.Min(rb.velocity.magnitude * bounceStrength, maxBounceForce);

            Debug.Log("bounceDirection " + bounceDirection);
            Debug.Log("bounceForce " + bounceForce);
            playerRb.AddForce(bounceDirection * bounceForce, ForceMode2D.Impulse);
        }

        // Destroy the bubble
        Destroy(gameObject);
    }

    public void DoPopEffect()
    {
        GameObject pop = Instantiate(popEffect, transform.position, Quaternion.identity);
        ParticleSystem particleSystem = pop.GetComponent<ParticleSystem>();
        float delay = particleSystem.main.duration + particleSystem.main.startLifetimeMultiplier;
        Destroy(pop, delay - 0.1f);
    }
}
