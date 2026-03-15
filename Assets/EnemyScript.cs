using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f; // Patrol movement speed
    public float chaseSpeed = 3.5f; // Speed when chasing the player
    public float raycastDistance = 0.5f; // Distance for ground detection
    public float attackRange = 5f; // Range within which the enemy starts chasing the player
    public LayerMask groundLayer; // LayerMask to detect the ground
    public Transform player; // Reference to the player's transform

    private bool movingRight = true; // Patrol direction
    private Rigidbody2D rb;
    private bool isChasingPlayer = false; // Tracks if the enemy is chasing the player

    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // Check if the player is within attack range
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        isChasingPlayer = distanceToPlayer <= attackRange;

        if (isChasingPlayer)
        {
            animator.SetBool ("isAttacking", true);
            ChasePlayer();
        }
        else
        {
            animator.SetBool ("isAttacking", false);
            Patrol();
        }
    }

    private void Patrol()
    {
        // Move the enemy in the patrol direction
        rb.velocity = new Vector2((movingRight ? 1 : -1) * moveSpeed, rb.velocity.y);

        // Check for ground ahead using Raycast
        Vector2 raycastDirection = movingRight ? Vector2.right : Vector2.left;
        Vector2 raycastOrigin = transform.position + new Vector3(raycastDirection.x * 0.5f, -0.5f, 0); // Adjust origin for ground detection

        bool isGroundAhead = Physics2D.Raycast(raycastOrigin, Vector2.down, raycastDistance, groundLayer);

        // If no ground ahead, flip direction
        if (!isGroundAhead)
        {
            Flip();
        }
    }

    private void ChasePlayer()
    {
        // Move towards the player's position
        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        rb.velocity = new Vector2(directionToPlayer.x * chaseSpeed, rb.velocity.y);

        // Flip the enemy sprite based on direction
        if ((directionToPlayer.x > 0 && !movingRight) || (directionToPlayer.x < 0 && movingRight))
        {
            Flip();
        }
    }

    private void Flip()
    {
        movingRight = !movingRight;
        transform.localScale = new Vector3(movingRight ? 5 : -5, 5, 1); // Flip the sprite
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
        // Draw raycast for ground detection
        Vector2 raycastDirection = movingRight ? Vector2.right : Vector2.left;
        Vector2 raycastOrigin = transform.position + new Vector3(raycastDirection.x * 0.5f, -0.5f, 0);

        Gizmos.color = Color.red;
        Gizmos.DrawLine(raycastOrigin, raycastOrigin + Vector2.down * raycastDistance);

        // Draw attack range for visualization
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
