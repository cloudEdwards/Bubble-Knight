using UnityEngine;
using UnityEngine.SceneManagement;

public class SpikeEnemy : MonoBehaviour
{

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
}
