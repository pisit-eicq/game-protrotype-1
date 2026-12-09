using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public float speed = 3f;
    private Transform playerTransform;
    private Rigidbody2D rb;
    Vector2 moveDirection;

    private void Awake(){
        rb = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerTransform)
        {
            Vector3 direction = (playerTransform.position - transform.position).normalized;
            moveDirection = direction;
        }
    }

    private void FixedUpdate(){
        if (playerTransform)
        {
            rb.linearVelocity = new Vector2(moveDirection.x, moveDirection.y) * speed;
        }
    }

    public void Die()
    {
        Destroy(gameObject);
    }
    
}
