using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public GameObject itemPrefab; // Prefab of item
    public float spawnInterval = 6f; // 6s
    public float mapWidth = 8f;  // map width
    public float mapHeight = 4f; // map height

    void Start()
    {
        InvokeRepeating("SpawnItem", 2f, spawnInterval);
        // Start spawning after 2s and repeat every 6s
    }

    void SpawnItem()
    {
        float x = Random.Range(-mapWidth, mapWidth);
        float y = Random.Range(-mapHeight, mapHeight);

        Vector2 spawnPos = new Vector2(x, y);

        GameObject newItem = Instantiate(itemPrefab, spawnPos, Quaternion.identity);

        // Self-destruct after 5s if uncollected
        Destroy(newItem, 5f);
    }
}