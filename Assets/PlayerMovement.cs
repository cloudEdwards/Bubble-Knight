using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpPower = 10f;
    public float maxJumpCharge = 2f;
    private float jumpCharge = 0f;
    public bool isGrounded;

    [SerializeField]
    protected float wallDetectDistance = 0.6f;

    public LayerMask wallLayer; // Layer for detecting walls

    private Rigidbody2D rb;
    private bool isTouchingWall; // Tracks if the player is touching a wall

    public Image jumpChargeRadial; // Reference to the radial jump charge image
    public Vector3 sliderOffset = new Vector3(0, -1.5f, 0); // Offset below the player

    private SpriteRenderer spriteRenderer; // Reference to the SpriteRenderer
    private Animator animator; // Reference to the Animator

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        
        // Initialize radial slider
        if (jumpChargeRadial != null)
        {
            jumpChargeRadial.fillAmount = 0;
        }
    }

    void Update()
    {
        // Horizontal movement
        float horizontal = Input.GetAxis("Horizontal");

        // Handle movement only if grounded or not colliding with a wall
        if (isGrounded || !isTouchingWall)
        {
            rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);
        }

        // Handle jump charging
        if (Input.GetKey(KeyCode.Space) && isGrounded)
        {
            jumpCharge += Time.deltaTime;
            jumpCharge = Mathf.Clamp(jumpCharge, 0, maxJumpCharge);

            // Update radial slider
            if (jumpChargeRadial != null)
                jumpChargeRadial.fillAmount = jumpCharge / maxJumpCharge;
        }

        // Handle jumping
        if (Input.GetKeyUp(KeyCode.Space) && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpPower * jumpCharge);
            jumpCharge = 0f;// Reset radial slider
            
            if (jumpChargeRadial != null)
                jumpChargeRadial.fillAmount = 0;
        }


        // Update slider position
        UpdateSliderPosition();

        // Check wall collision state
        CheckWallCollision(horizontal);

        // Update animations and sprite flipping
        UpdateSpriteAndAnimations(horizontal);
    }

    void UpdateSliderPosition()
    {
        if (jumpChargeRadial != null)
        {
            jumpChargeRadial.transform.position = transform.position + sliderOffset;
        }
    }

    void CheckWallCollision(float horizontal)
    {
        // Check for wall collision on the left or right using raycasts
        Vector2 raycastDirection = horizontal > 0 ? Vector2.right : Vector2.left;

        float raycastDistance = wallDetectDistance; // Adjust based on your character size
        RaycastHit2D wallHit = Physics2D.Raycast(transform.position, raycastDirection, raycastDistance, wallLayer);

        // Update isTouchingWall based on raycast result
        isTouchingWall = wallHit.collider != null && !isGrounded;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        if ((collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Bubble")) && collision.contacts[0].normal.y > 0.5f)
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    void UpdateSpriteAndAnimations(float horizontal)
    {
        // Flip the sprite based on the horizontal movement direction
        if (horizontal < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (horizontal > 0)
        {
            spriteRenderer.flipX = false;
        }

        // Update animations
        if (Mathf.Abs(horizontal) > 0.1f)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

        // animator.SetBool("isGrounded", isGrounded);
    }

    void OnDrawGizmos()
    {
        // Optional: Draw raycasts for debugging
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * wallDetectDistance);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.left * wallDetectDistance);
    }
}
