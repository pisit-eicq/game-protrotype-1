using UnityEngine;

public class TrailHazard : MonoBehaviour
{
    // Calculate Damage version
    // private int damagePerTick = 10;
    // private float tickInterval = 0.4f;
    // private float tickTimer;

    // public void Setup(int damage, float lifeTime)
    // {
    //     damagePerTick = damage;
    //     Destroy(gameObject, lifeTime);
    // }

    // void Update()
    // {
    //     if (tickTimer > 0) tickTimer -= Time.deltaTime;
    // }

    // void OnTriggerStay2D(Collider2D other)
    // {
    //     if (tickTimer <= 0f && other.CompareTag("Enemy"))
    //     {
    //         other.SendMessage("TakeDamage", damagePerTick, SendMessageOptions.DontRequireReceiver);
    //         tickTimer = tickInterval;
    //     }
    // }

    // Kill on contact version
    public void Setup(float lifeTime)
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyScript>()?.Die();
        }
    }
}
