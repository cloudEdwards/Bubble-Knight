using UnityEngine;

public class BubbleFrozen : MonoBehaviour
{
    public float floatSpeed = 2f;
    public float maxHeight = 5f;
    private float countdown = 0f;
    private float freezeTime = 30f;
    private Rigidbody2D rb;

    public float airTurbulenceStrength = 1f; // Strength of random turbulence forces
    public float airResistance = 0.95f; // Rate at which the bubble slows down (closer to 1 = slower decay)

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        countdown = freezeTime;
    }

    void FixedUpdate()
    {
        ApplyAirTurbulence();
        ApplyAirResistance();
        countdown--;
    }

    void Update()
    {
        if (countdown <= 0f) {
            Rigidbody2D rb = GetComponent<Rigidbody2D>();
            rb.velocity = Vector2.zero;
            rb.gravityScale = 0f; // Freeze the bubble
            rb.bodyType = RigidbodyType2D.Static;
            rb.sharedMaterial = null;
        }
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
}
