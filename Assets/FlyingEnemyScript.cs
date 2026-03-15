using UnityEngine;
using UnityEngine.SceneManagement;

public class FlyingEnemy : MonoBehaviour
{
    public float moveSpeed = 3f; // Movement speed
    public float changeDirectionInterval = 2f; // Time interval for random direction changes
    public float raycastDistance = 0.5f; // Distance for wall detection
    public float chaseSpeed = 5f; // Speed when chasing the player
    public float attackRange = 5f; // Range to detect and chase the player
    public LayerMask obstacleLayer; // LayerMask for detecting obstacles
    public Transform player; // Reference to the player's Transform

    private Rigidbody2D rb;
    private Vector2 movementDirection;
    private float timeSinceDirectionChange;
    private bool isChasingPlayer = false; // Track if the enemy is chasing the player
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; // Disable gravity for flying movement
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; // Prevent unwanted rotation
        animator = GetComponent<Animator>();
        ChooseRandomDirection();
    }

    void Update()
    {
        // Check if the player is within attack range
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        isChasingPlayer = distanceToPlayer <= attackRange;

        if (isChasingPlayer)
        {
            animator?.SetBool("isAttacking", true);
            ChasePlayer();
        }
        else
        {
            animator?.SetBool("isAttacking", false);
            RoamRandomly();
        }
    }

    private void RoamRandomly()
    {
        // Move in the current direction
        rb.velocity = movementDirection * moveSpeed;

        // Change direction periodically
        timeSinceDirectionChange += Time.deltaTime;
        if (timeSinceDirectionChange >= changeDirectionInterval)
        {
            ChooseRandomDirection();
            timeSinceDirectionChange = 0;
        }

        // Detect obstacles and turn around if necessary
        if (IsObstacleAhead())
        {
            movementDirection = -movementDirection;
        }
    }

    private void ChasePlayer()
    {
        // Move towards the player
        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        rb.velocity = directionToPlayer * chaseSpeed;
    }

    private void ChooseRandomDirection()
    {
        // Choose a random direction
        float angle = Random.Range(0, 360f) * Mathf.Deg2Rad;
        movementDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }

    private bool IsObstacleAhead()
    {
        // Check for walls using a raycast
        Vector2 raycastOrigin = transform.position;
        RaycastHit2D hit = Physics2D.Raycast(raycastOrigin, movementDirection, raycastDistance, obstacleLayer);
        return hit.collider != null;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HandlePlayerCollision();
        }
        else if (collision.gameObject.CompareTag("Bubble"))
        {
            Destroy(collision.gameObject); // Pop the bubble
        }
    }

    private void HandlePlayerCollision()
    {
        // Display "You Died" message
        Debug.Log("You Died!");

        // Restart the level
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDrawGizmos()
    {
        // Draw raycast for obstacle detection
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + (Vector3)(movementDirection * raycastDistance));

        // Draw attack range
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
