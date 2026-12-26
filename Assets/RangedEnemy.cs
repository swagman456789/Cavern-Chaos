using UnityEngine;

public class RangedEnemy : MonoBehaviour //ranged enemy moving and shooting
{
    public Transform player;

    public float speed = 2f; 
    public float detectionRange = 8f;
    public float preferredDistance = 6f;
    public float retreatDistance = 3f;

    public GameObject arrowPrefab;
    public Transform firePoint;
    public float arrowSpeed = 18f;
    public float shootCooldown = 1.5f;
    public float reactionTime = 0.4f;

    private Rigidbody2D rb;
    private float lastShootTime;
    private float visibleTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (player == null)
        {
            return;
        }

        HandleMovement();

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange) //detection range of the player
        {
            visibleTimer += Time.deltaTime;

            if (visibleTimer >= reactionTime &&
                Time.time > lastShootTime + shootCooldown)
            {
                ShootArrow(); //shoot at playee
                lastShootTime = Time.time;
            }
        }
        else
        {
            visibleTimer = 0f;
        }
    }

    void HandleMovement() //aimovement
    {
        float distance = Vector2.Distance(transform.position, player.position);
        float direction = Mathf.Sign(player.position.x - transform.position.x);

        //force to face player
        if (direction != Mathf.Sign(transform.localScale.x))
        {
            Vector3 ls = transform.localScale;
            ls.x *= -1;
            transform.localScale = ls;
        }

        //move
        if (distance > preferredDistance)
        {
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
        }
        else if (distance < retreatDistance)
        {
            rb.linearVelocity = new Vector2(-direction * speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
    }

    void ShootArrow() //shoot
    {
        Vector2 rawDir = (player.position - firePoint.position).normalized;
        Vector2 snappedDir = SnapToEightDirections(rawDir);

        GameObject obj = Instantiate(arrowPrefab, firePoint.position, Quaternion.identity);

        float angle = Mathf.Atan2(snappedDir.y, snappedDir.x) * Mathf.Rad2Deg;
        obj.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        ArrowProjectile normal = obj.GetComponent<ArrowProjectile>();
        if (normal != null)
        {
            normal.Launch(snappedDir, arrowSpeed, gameObject);
            return;
        }

        ArrowExplosive bomb = obj.GetComponent<ArrowExplosive>(); //can shoot explosive arrows
        if (bomb != null)
        {
            bomb.Launch(snappedDir, arrowSpeed, gameObject);
            return;
        }
    }

    Vector2 SnapToEightDirections(Vector2 dir) //restrict to 8 directions
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        float snappedAngle = Mathf.Round(angle / 45f) * 45f;
        float rad = snappedAngle * Mathf.Deg2Rad;

        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
    }
}