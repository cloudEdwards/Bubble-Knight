using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public GameObject bubblePrefab; // Bubble prefab to spawn
    public float spawnInterval = 1f; // Time between spawns
    public float popInterval = 2f; // Time between pops
    public Vector2 spawnAreaMin = new Vector2(-5f, -5f); // Bottom-left corner of spawn area
    public Vector2 spawnAreaMax = new Vector2(5f, 5f); // Top-right corner of spawn area

    private float spawnTimer = 0f; // Timer for bubble spawning
    private float popTimer = 0f; // Timer for popping bubbles
    private Transform bubblesContainer; // Parent object to organize spawned bubbles

    void Start()
    {
        // Create a parent object for bubbles
        bubblesContainer = new GameObject("BubblesContainer").transform;
    }

    void Update()
    {
        // Spawn bubbles at regular intervals
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= spawnInterval)
        {
            SpawnBubble();
            spawnTimer = 0f;
        }

        // Pop a random bubble at regular intervals
        popTimer += Time.deltaTime;
        if (popTimer >= popInterval)
        {
            PopRandomBubble();
            popTimer = 0f;
        }

        // Check for key press to start the game
        if (Input.anyKeyDown)
        {
            LoadLevelOne();
        }
    }

    void SpawnBubble()
    {
        // Randomize spawn position within defined area
        float x = Random.Range(spawnAreaMin.x, spawnAreaMax.x);
        float y = Random.Range(spawnAreaMin.y, spawnAreaMax.y);
        Vector2 spawnPosition = new Vector2(x, y);

        // Instantiate the bubble
        GameObject bubble = Instantiate(bubblePrefab, spawnPosition, Quaternion.identity, bubblesContainer);
        bubble.GetComponent<Rigidbody2D>().AddForce(new Vector2(Random.Range(-5, 5), Random.Range(-5, 5)), ForceMode2D.Impulse);
    }

    void PopRandomBubble()
    {
        // Check if there are bubbles in the scene
        if (bubblesContainer.childCount > 0)
        {
            // Pick a random bubble and destroy it
            int randomIndex = Random.Range(0, bubblesContainer.childCount);
            Transform bubble = bubblesContainer.GetChild(randomIndex);
            bubble.gameObject.GetComponent<BubbleStandard>().DoPopEffect();
        }
    }

    void LoadLevelOne()
    {
        SceneManager.LoadScene("Level 1");
    }

    void OnDrawGizmos()
    {
        // Set Gizmo color
        Gizmos.color = Color.cyan;

        // Draw a transparent rectangle to show the spawn area
        Vector3 center = new Vector3((spawnAreaMin.x + spawnAreaMax.x) / 2, (spawnAreaMin.y + spawnAreaMax.y) / 2, 0);
        Vector3 size = new Vector3(spawnAreaMax.x - spawnAreaMin.x, spawnAreaMax.y - spawnAreaMin.y, 0);
        Gizmos.DrawWireCube(center, size);
    }
}
