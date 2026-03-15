using UnityEngine;

public class FollowCamera2D : MonoBehaviour
{
    public Transform target; // The player to follow
    public float smoothSpeed = 0.001f; // How smoothly the camera follows
    public float verticalSmoothSpeed = 0.01f; // Smoothness for horizontal movement

    public Vector2 offset = new Vector2(0f, 2f); // Horizontal and vertical offset

    // Define camera bounds (set these in the Inspector or calculate dynamically)
    public float minX, maxX;
    public float minY, maxY;

    void FixedUpdate()
    {
        if (target == null) return;

        // Desired position for the camera
        float targetX = target.position.x + offset.x;
        float targetY = target.position.y + offset.y;

        // Desired position for the camera
        Vector3 desiredPosition = new Vector3(
            target.position.x + offset.x,
            target.position.y + offset.y,
            transform.position.z // Keep the Z position fixed
        );

        // Smoothly interpolate between the current and desired positions
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
          // Smoothly interpolate horizontal and vertical positions separately
        float smoothedX = Mathf.Lerp(transform.position.x, targetX, smoothSpeed);
        float smoothedY = Mathf.Lerp(transform.position.y, targetY, verticalSmoothSpeed);


        // Clamp the camera position within the bounds
        smoothedPosition.x = Mathf.Clamp(smoothedX, minX, maxX);
        smoothedPosition.y = Mathf.Clamp(smoothedY, minY, maxY);

        // Apply the final position to the camera
        transform.position = smoothedPosition;
    }

    void OnDrawGizmos()
    {
        // Set Gizmo color
        Gizmos.color = Color.cyan;

        // Draw a transparent rectangle to show the spawn area
        Vector3 center = new Vector3((minX + maxX) / 2, (minY + maxY) / 2, 0);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 0);
        Gizmos.DrawWireCube(center, size);
    }
}
