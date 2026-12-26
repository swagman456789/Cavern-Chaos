using UnityEngine;

public class MovingPlatformNew : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float moveSpeed = 2f;

    private Vector3 targetPoint;

    public Collider2D playerBodyCollider;

    public void Start()
    {
        targetPoint = pointB.position;
    }

    void Update()
    {
        if (Vector2.Distance(transform.position, pointA.position) < 0.05f) {
            targetPoint = pointB.position;
        }
        if (Vector2.Distance(transform.position, pointB.position) < 0.05f)
        {
            targetPoint = pointA.position;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPoint, moveSpeed * Time.deltaTime);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Something entered trigger: " + collision.name);
        if (collision.CompareTag("Player") && collision == playerBodyCollider)
        {
            Debug.Log("Player entered platform trigger");
            collision.transform.parent = this.transform;
        }
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && collision == playerBodyCollider)
        {
            collision.transform.parent = null;
        }
    }
}
