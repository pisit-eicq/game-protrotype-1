using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float pushForce = 10f;
    public bool resetVelocity = true;
    private Rigidbody2D rb;
    private Camera mainCam;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PushOppositeToMouse();
        }
    }

    void PushOppositeToMouse()
    {
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        Vector2 oppositeDirection = ((Vector2)transform.position - (Vector2)mouseWorldPos).normalized;

        if (resetVelocity)
        {
            rb.linearVelocity = Vector2.zero;
        }

        rb.AddForce(oppositeDirection * pushForce, ForceMode2D.Impulse);
    }
}
