using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private Camera mainCam;
    private Vector3 mousePos;
    private Rigidbody2D rb;
    public float force;
    public float lifeTime = 3f;

    private bool canPierce = false;
    private bool canBounce = false;
    private Vector2 lastVelocity;
    private bool isAutoShoot = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (!isAutoShoot)
        {
            mainCam = Camera.main;
            mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);

            Vector2 direction = ((Vector2)mousePos - (Vector2)transform.position).normalized;
            SetDirection(direction);
        }

        PlayerStats stats = FindAnyObjectByType<PlayerStats>();
        if (stats != null)
        {
            canPierce = stats.canPierce;
            canBounce = stats.canBounce;
        }

        Destroy(gameObject, lifeTime);
    }

    void FixedUpdate()
    {
        lastVelocity = rb.linearVelocity;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyScript>()?.Die();

            if (canPierce) return;

            if (canBounce)
            {
                BounceOffTarget(other.transform.position);
                return;
            }
            Destroy(gameObject);
        }
        else
        {
            if (canBounce)
            {
                BounceOffTarget(other.ClosestPoint(transform.position));
                return;
            }
            Destroy(gameObject);
        }
        
    }

    private void BounceOffTarget(Vector2 hitPoint)
    {
        Vector2 normal = ((Vector2)transform.position - hitPoint).normalized;
        if (normal == Vector2.zero) normal = -lastVelocity.normalized;

        Vector2 reflectDir = Vector2.Reflect(lastVelocity.normalized, normal);
        rb.linearVelocity = reflectDir * force;

        float angle = Mathf.Atan2(reflectDir.y, reflectDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
 
    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetDirection(Vector2 dir)
    {
        isAutoShoot = true;
        if (rb == null) rb = GetComponent<Rigidbody2D>();

        Vector2 normalizedDir = dir.normalized;
        rb.linearVelocity = normalizedDir * force;

        float angle = Mathf.Atan2(normalizedDir.y, normalizedDir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
