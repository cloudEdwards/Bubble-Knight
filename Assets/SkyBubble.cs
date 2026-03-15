using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SkyBubble : MonoBehaviour
{
    public GameObject popEffect; // Optional particle effect for popping
    [SerializeField]
    protected string levelName = "Level 2";

    public float moveDuration = 1.5f; // Time to move the object to the center
    public float spinDuration = 3f; // Time to complete three spins
    public int spinCount = 3; // Number of spins

    void OnTriggerEnter2D(Collider2D other) {
        if (other.gameObject.CompareTag("Player"))
        {
            StartCoroutine(HandleLevelEnd(other.gameObject));
        }
    }

    public void DoPopEffect()
    {
        GameObject pop = Instantiate(popEffect, transform.position, Quaternion.identity);
        ParticleSystem particleSystem = pop.GetComponent<ParticleSystem>();
        float delay = particleSystem.main.duration + particleSystem.main.startLifetimeMultiplier;
        Destroy(pop, delay - 0.1f);
    }

    void LoadNextLevel()
    {
        SceneManager.LoadScene(levelName);
    }

    private IEnumerator HandleLevelEnd(GameObject other)
    {
        if (other == null) yield break;

        // Save the initial position and calculate the center point
        Vector3 startPosition = other.transform.position;
        Vector3 centerPoint = transform.position;

        // Move the object to the center
        float elapsed = 0f;
        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / moveDuration;

            other.transform.position = Vector3.Lerp(startPosition, centerPoint, t);
            yield return null;
        }

        // Ensure the object is perfectly centered
        other.transform.position = centerPoint;
        other.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        DoPopEffect();

        // Spin the object around the center
        float spinElapsed = 0f;
        while (spinElapsed < spinDuration)
        {
            if (spinElapsed >= spinDuration * 0.75f) {
                // hide bubble and player
                gameObject.GetComponent<SpriteRenderer>().enabled = false;
                other.GetComponent<SpriteRenderer>().enabled = false;
                other.GetComponent<LineRenderer>().enabled = false;
                DoPopEffect();
            }

            spinElapsed += Time.deltaTime;
            float angle = Mathf.Lerp(0, 360 * spinCount, spinElapsed / spinDuration);
            other.transform.rotation = Quaternion.Euler(0, 0, angle);
            yield return null;
        }

        // Ensure the object stops at the final rotation angle
        other.transform.rotation = Quaternion.identity;
        LoadNextLevel();
    }
}
