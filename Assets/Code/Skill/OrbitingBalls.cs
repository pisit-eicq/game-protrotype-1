using System.Collections.Generic;
using UnityEngine;

public class OrbitingBalls : BaseSkill
{
    public float orbitRadius = 1f;
    private List<GameObject> spawnedBalls = new List<GameObject>();
    private float currentAngle;

    protected override void OnLevelChanged()
    {
        foreach (var ball in spawnedBalls)
        {
            if (ball != null) Destroy(ball);
        }
        spawnedBalls.Clear();

        int ballCount = data.countPerLevel[LevelIndex];
        for (int i = 0; i < ballCount; i++)
        {
            GameObject ball = Instantiate(data.prefab, transform.position, Quaternion.identity);
            ball.AddComponent<OrbitBallHitbox>();
            spawnedBalls.Add(ball);
        }
    }

    void LateUpdate()
    {
        if (spawnedBalls.Count == 0) return;

        float rotateSpeed = data.valuePerLevel[LevelIndex];
        currentAngle = (currentAngle + rotateSpeed * Time.deltaTime) % 360f;
        float angleStep = 360f / spawnedBalls.Count;

        Vector2 playerCenter = transform.position;

        for (int i = 0; i < spawnedBalls.Count; i++)
        {
            if (spawnedBalls[i] == null) continue;

            float rad = (currentAngle + (i * angleStep)) * Mathf.Deg2Rad;
            Vector2 offset = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * orbitRadius;

            spawnedBalls[i].transform.position = playerCenter + offset;
        }
    }

    void OnDestroy()
    {
        foreach (var ball in spawnedBalls)
            if (ball != null) Destroy(ball);
    }

}

public class OrbitBallHitbox : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyScript>()?.Die();
        }
    }
}
