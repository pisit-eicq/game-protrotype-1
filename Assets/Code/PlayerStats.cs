using UnityEngine;

public class PlayerStats : MonoBehaviour
{

    public float damageReduction = 0f;
    //public int contactDamage = 0;
    public bool canKillOnContact = false;
    public float contactCooldown = 0.5f;

    public bool canPierce = false;
    public bool canBounce = false;

    private float contactTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (contactTimer > 0) contactTimer -= Time.deltaTime;
    }

    public int CalculateIncomingDamage(int rawDamage)
    {
        float finalDamage = rawDamage * (1f - damageReduction);
        return Mathf.Max(1, Mathf.RoundToInt(finalDamage));
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (canKillOnContact && collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<EnemyScript>()?.Die();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (canKillOnContact && other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyScript>()?.Die();
        }
    }

    // Calculate contact damage
    // void OnCollisionStay2D(Collision2D collision)
    // {
    //     if (contactDamage > 0 && contactTimer <= 0f && collision.gameObject.CompareTag("Enemy"))
    //     {
    //         collision.gameObject.SendMessage("TakeDamage", contactDamage, SendMessageOptions.DontRequireReceiver);
    //         contactTimer = contactCooldown;
    //     }
    // }
}
