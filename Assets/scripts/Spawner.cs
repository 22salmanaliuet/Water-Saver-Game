using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject cleanDropPrefab;
    public GameObject pollutedDropPrefab;

    public float spawnInterval = 1f; // How often drops spawn
    public float pollutedDropChance = 0.2f; // 20% chance for a polluted drop

    private float timer = 0f;
    private float spawnBoundsX;

    void Start()
    {
        // Calculate where we can safely spawn drops based on camera width
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = cameraHeight * Camera.main.aspect;
        spawnBoundsX = cameraWidth - 0.5f;
    }

    void Update()
    {
        // Only spawn if game is playing
        if (GameManager.Instance != null && !GameManager.Instance.IsGamePlaying())
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnDrop();
            timer = 0f;
            
            // Slightly speed up spawning over time for difficulty
            if (spawnInterval > 0.4f)
            {
                spawnInterval -= 0.01f;
            }
        }
    }

    void SpawnDrop()
    {
        // Pick a random X position
        float randomX = Random.Range(-spawnBoundsX, spawnBoundsX);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0f);

        // Decide which drop to spawn based on random chance
        GameObject prefabToSpawn = cleanDropPrefab;
        if (Random.value < pollutedDropChance)
        {
            prefabToSpawn = pollutedDropPrefab;
        }

        Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
    }
}
