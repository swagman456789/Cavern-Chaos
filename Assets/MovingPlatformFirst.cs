using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float moveSpeed = 2f;
    public float waitTime = 1f;

    private Rigidbody2D rb;
    private Vector2 targetPoint;

    private float waitTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        targetPoint = pointB.position;
    }

    void FixedUpdate()
    {
        if (waitTimer > 0)
        {
            waitTimer -= Time.fixedDeltaTime;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = (targetPoint - rb.position).normalized;

        rb.linearVelocity = direction * moveSpeed;

        if (Vector2.Distance(rb.position, targetPoint) < 0.05f)
        {
            targetPoint = (targetPoint == (Vector2)pointA.position) ? pointB.position : pointA.position;
            waitTimer = waitTime;
        }
    }
}