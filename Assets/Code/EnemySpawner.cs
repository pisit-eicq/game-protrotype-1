using UnityEngine;

public class EnemySpawner : MonoBehaviour
{

    public GameObject enemy;
    public float spawnInterval = 1.5f;
    public float spawnRadius = 5f;
    private Transform playerTransform;
    private float timer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        Vector2 spawnPosition = (Vector2)playerTransform.position + (randomDirection * spawnRadius);
        Instantiate(enemy, spawnPosition, Quaternion.identity);
    }
}
