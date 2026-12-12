using UnityEngine;

public class AutoShoot : BaseSkill
{
    private float timer;
    private float currentCooldown;

    protected override void OnLevelChanged()
    {
        currentCooldown = data.valuePerLevel[LevelIndex];
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Transform nearest = FindNearestEnemy();
            if (nearest != null)
            {
                ShootAt(nearest.position);
                timer = currentCooldown;
            }
        }
    }

    private Transform FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform closest = null;
        float minDist = Mathf.Infinity;
        Vector2 playerPos = transform.position;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(playerPos, enemy.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = enemy.transform;
            }
        }
        return closest;
    }

    private void ShootAt(Vector3 targetPos)
    {
        Vector2 dir = ((Vector2)targetPos - (Vector2)transform.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        GameObject bulletObj = Instantiate(data.prefab, transform.position, Quaternion.Euler(0f, 0f, angle));

        BulletScript bullet = bulletObj.GetComponent<BulletScript>();
        if (bullet != null)
        {
            bullet.SetDirection(dir);
        }
    }
}
