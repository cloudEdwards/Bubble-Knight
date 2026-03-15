using UnityEngine;

public class PlayerShoot : MonoBehaviour
{
    private Animator animator; // Reference to the Animator
    [SerializeField]
    protected Animator wandAnimator; // Reference to the Bubble Wand Animator

    private SpriteRenderer spriteRenderer; // Reference to the SpriteRenderer
    [SerializeField]
    protected SpriteRenderer wandSpriteRenderer; // Reference to the Bubble wand SpriteRenderer
    [SerializeField]
    protected GameObject wandFocus;

    public GameObject bubbleWrap;
    public GameObject bubblePrefab;
    protected GameObject originalBubblePrefab;
    [SerializeField]
    protected int bubbleCountLimit = 5;
    private int ammoCount = 0;
    private bool isPowerUpActive = false;
    
    
    public Transform shootPoint;
    public float maxShootForce = 15f; // Maximum force for shooting
    public float minShootForce = 5f;  // Minimum force for shooting
    public float maxChargeTime = 2f;  // Maximum time to fully charge

    [SerializeField]
    protected LineRenderer lineRenderer;
    private Vector2 aimDirection;

    [SerializeField]
    protected float lineLength = 3f;
    [SerializeField]
    protected Color startColor = Color.white;
    [SerializeField]
    protected Color endColor = Color.blue;

    private float chargeTime = 0f; // Current charge time
    private bool isCharging = false;

    // Offset to prevent bubbles colliding with the player immediately
    public float shootOffset = 0.2f;

    // Limit aiming angle to avoid aiming directly downward
    public float minAimAngle = -15f;
    public float maxAimAngle = 15f;

    void Start()
    {
        animator = GetComponent<Animator>();
        originalBubblePrefab = bubblePrefab;
        spriteRenderer = GetComponent<SpriteRenderer>();
        wandSpriteRenderer.enabled = false;
    }

    void Update()
    {
        // Get the mouse position in world space
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        aimDirection = (mousePosition - shootPoint.position).normalized;

        // Limit the aiming angle (prevent aiming directly down)
        LimitAimAngle();

        // Update the aiming line
        UpdateAimingLine();

        // Start charging when the mouse button is pressed
        if (Input.GetMouseButtonDown(0))
        {
            animator.SetBool("isShooting", true);
            wandAnimator.SetBool("isShooting", true);
            wandSpriteRenderer.enabled = true;
            isCharging = true;
            chargeTime = 0f; // Reset charge time

            if (aimDirection.x > 0) {
                // wandSpriteRenderer.flipX = false;
                FlipXWand(false);
            } else {
                // wandSpriteRenderer.flipX = true;
                FlipXWand(true);
            }
        }

        // Continue charging while the button is held
        if (Input.GetMouseButton(0) && isCharging)
        {
            chargeTime += Time.deltaTime;
            chargeTime = Mathf.Clamp(chargeTime, 0, maxChargeTime); // Clamp charge time to max
            UpdateAimingLine();
        }

        // Shoot when the mouse button is released
        if (Input.GetMouseButtonUp(0) && isCharging)
        {
            ShootBubble();
            isCharging = false;
            ResetAimingLine();
            animator.SetBool("isShooting", false);
            wandAnimator.SetBool("isShooting", false);
            wandSpriteRenderer.enabled = false;
        }

        if (ammoCount <= 0) {
            DeactivatePowerUp();
        }
    }

    void FlipXWand(bool flipX)
    {
        Vector3 newScale = wandFocus.transform.localScale;
        if ((flipX && newScale.x > 0f) || (! flipX && newScale.x < 0f)) {
            newScale.x *= -1;
        }
        
        wandFocus.transform.localScale = newScale;
        spriteRenderer.flipX = flipX;
    }

    void UpdateAimingLine()
    {
        if (lineRenderer == null)
            return;

        // Calculate the line length based on charge
        float chargePercentage = chargeTime / maxChargeTime;
        float currentLineLength = lineLength * (1 - chargePercentage); // Shortens as charge increases
        currentLineLength = Mathf.Max(0.5f, currentLineLength); // Ensure a minimum visible length

        // Set the start position (shoot point)
        lineRenderer.SetPosition(0, shootPoint.position);

        // Set the end position (direction of aim scaled by length)
        Vector3 endPosition = shootPoint.position + (Vector3)aimDirection.normalized * currentLineLength;
        lineRenderer.SetPosition(1, endPosition);

        // Optionally adjust color/width to reflect charging
        lineRenderer.startColor = Color.Lerp(startColor, endColor, chargePercentage);
        lineRenderer.endColor = Color.Lerp(startColor, endColor, chargePercentage);
        lineRenderer.startWidth = 0.05f + (0.05f * chargePercentage); // Slight width increase
        lineRenderer.endWidth = 0.05f + (0.05f * chargePercentage);
    }

    void ResetAimingLine()
    {
        if (lineRenderer == null)
            return;

        // Reset the line to its default appearance
        lineRenderer.startWidth = 0.05f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.startColor = startColor;
        lineRenderer.endColor = startColor;

        // Reset the line length to default
        Vector3 defaultEndPosition = shootPoint.position + (Vector3)aimDirection.normalized * lineLength;
        lineRenderer.SetPosition(1, defaultEndPosition);
        chargeTime = 0f; // Reset charge time
    }

    void ShootBubble()
    {
        if (bubblePrefab == null || shootPoint == null)
            return;

        LimitBubbles();

        // Apply offset to prevent collision with the player
        Vector3 shootOffsetPosition = shootPoint.position + (Vector3)(aimDirection * shootOffset);

        // Instantiate the bubble at the shoot position with an offset
        GameObject bubble = Instantiate(bubblePrefab, shootOffsetPosition, Quaternion.identity);
        bubble.transform.parent = bubbleWrap.transform;

        Rigidbody2D bubbleRb = bubble.GetComponent<Rigidbody2D>();
        if (bubbleRb != null)
        {
            // Calculate the force based on the charge
            float chargePercentage = chargeTime / maxChargeTime;
            float shootForce = Mathf.Lerp(minShootForce, maxShootForce, chargePercentage);

            // Apply force in the aiming direction
            bubbleRb.AddForce(aimDirection * shootForce, ForceMode2D.Impulse);

            if (ammoCount > 0) {
                ammoCount --;
            }
        }
    }

    void LimitBubbles()
    {
        if (bubbleWrap.transform.childCount >= bubbleCountLimit) {
            // Destroy first child
            Destroy(bubbleWrap.transform.GetChild(0).gameObject);
        }
    }

    // Limit the aim direction to the specified angle range
    void LimitAimAngle()
    {
        // Calculate the angle based on aim direction
        float angle = Mathf.Atan2(aimDirection.y, aimDirection.x) * Mathf.Rad2Deg;

         // If the angle is within the excluded range, adjust it
        if (angle > minAimAngle && angle < maxAimAngle)
        {
            // Exclude the range by shifting the angle outside of it
            if (angle < 0)
                angle = minAimAngle - 1f;  // Push to the left
            else
                angle = maxAimAngle + 1f;  // Push to the right
        }

        // Recalculate the aimDirection based on the adjusted angle
        float angleRad = angle * Mathf.Deg2Rad;
        aimDirection = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad));
    }

    // Call this method when the player picks up a power-up
    public void ActivatePowerUp(GameObject newBubblePrefab, int ammo)
    {
        if (isPowerUpActive) return;

        isPowerUpActive = true;
        bubblePrefab = newBubblePrefab; // Set the new bubble prefab
        ammoCount = ammo;
    }

    private void DeactivatePowerUp()
    {
        bubblePrefab = originalBubblePrefab; // Revert to the original prefab
        isPowerUpActive = false;
    }
}
