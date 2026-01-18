using UnityEngine;

public class LeafSpawner : MonoBehaviour
{
    [Header("Spawn Point")]
    public Transform leftSpawnPoint;

    [Header("Leaf")]
    public GameObject leafPrefab;

    [Header("Spawn Interval Settings")]
    public float startSpawnInterval = 2f;   // starts at 2
    public float minSpawnInterval = 1f;     // lowest is 1
    public float intervalDecreaseRate = 0.05f; // per second

    [Header("Y Spawn Range (Magic Numbers OK)")]
    public float minSpawnY = -5f;
    public float maxSpawnY = 5f;

    float currentSpawnInterval;
    float timer;

    void Start()
    {
        currentSpawnInterval = startSpawnInterval;
    }

    void Update()
    {
        UpdateSpawnInterval();

        timer += Time.deltaTime;

        if (timer >= currentSpawnInterval)
        {
            SpawnLeaf();
            timer = 0f;
        }
    }

    void UpdateSpawnInterval()
    {
        currentSpawnInterval -= intervalDecreaseRate * Time.deltaTime;
        currentSpawnInterval = Mathf.Max(currentSpawnInterval, minSpawnInterval);
    }

    void SpawnLeaf()
    {
        float randomY = Random.Range(minSpawnY, maxSpawnY);
        Vector2 spawnPos = new Vector2(leftSpawnPoint.position.x, randomY);

        GameObject leaf = Instantiate(leafPrefab, spawnPos, Quaternion.identity);

        LeafObstacle leafObstacle = leaf.GetComponent<LeafObstacle>();
        if (leafObstacle != null)
        {
            leafObstacle.moveDirection = Vector2.right;
        }
    }
}
