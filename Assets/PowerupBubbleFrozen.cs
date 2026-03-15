using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    public GameObject newBubblePrefab; // The new bubble prefab for the power-up
    public int powerUpCount = 5; // Ammo of the power-up effect

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerShoot playerShoot = other.GetComponent<PlayerShoot>();

        if (playerShoot != null)
        {
            playerShoot.ActivatePowerUp(newBubblePrefab, powerUpCount);
            Destroy(gameObject); // Destroy the power-up object after pickup
        }
    }
}
