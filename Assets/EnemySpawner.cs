using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnRate = 1f; // Time interval between enemy spawns


    private float timer;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnEnemyAtEdge();
            timer = 0f;
        }
    }

    void SpawnEnemyAtEdge()
    {
        // Get screen boundaries
        Vector2 screenBottomLeft = cam.ScreenToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector2 screenTopRight = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, cam.nearClipPlane));

        float left = screenBottomLeft.x;
        float right = screenTopRight.x;
        float bottom = screenBottomLeft.y;
        float top = screenTopRight.y;

        Vector2 spawnPos = Vector2.zero;

        // Choose a random edge: 0=left, 1=right, 2=bottom, 3=top
        int edge = Random.Range(0, 4);

        switch (edge)
        {
            case 0: // left
                spawnPos = new Vector2(left, Random.Range(bottom, top));
                break;
            case 1: // right
                spawnPos = new Vector2(right, Random.Range(bottom, top));
                break;
            case 2: // bottom
                spawnPos = new Vector2(Random.Range(left, right), bottom);
                break;
            case 3: // top
                spawnPos = new Vector2(Random.Range(left, right), top);
                break;
        }

        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}

