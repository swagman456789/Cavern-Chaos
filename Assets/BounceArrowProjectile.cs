using UnityEngine;

public class BounceArrowProjectile : MonoBehaviour
{
    public float speed = 20f;
    public int maxBounces = 3;
    public LayerMask hitLayers; //layers it can b ounce on (walls + floor)

    private float spawnTime;
    private float ownerIgnoreTime = 0.1f; //ensures player can't shoot themselves

    private Vector2 direction;
    private int bounceCount;
    private GameObject owner;

    public void Launch(Vector2 dir, float speedValue, GameObject ownerObject)
    {
        direction = dir.normalized;
        speed = speedValue;
        owner = ownerObject;
        spawnTime = Time.time;
    }

    void Update()
    {
        float remainingDistance = speed * Time.deltaTime;
        Vector2 position = transform.position;

        int safety = 0;

        while (remainingDistance > 0f && safety < 10)
        {
            safety++; //safety

            RaycastHit2D hit = Physics2D.CircleCast( //detects wall
                position,
                0.05f,
                direction,
                remainingDistance,
                hitLayers
            );

            if (hit.collider == null)
            {
                position += direction * remainingDistance;
                CheckForHits(position);
                break;
            }

            float moveDist = hit.distance; //move to hit point
            position += direction * moveDist;

            CheckForHits(position);//CHECK FOR SWITCHES AT IMPACT POINT

            position += hit.normal * 0.01f; //small offset to prevent sticking

            remainingDistance -= moveDist;

            if (bounceCount >= maxBounces)
            {
                transform.position = position;
                Destroy(gameObject); //destroy after max bounces
                return;
            }

            direction = Vector2.Reflect(direction, hit.normal).normalized; // reflect direction

            bounceCount++;
        }

        transform.position = position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    void CheckForHits(Vector2 position) //checks if hits anything
    {
        Collider2D[] overlaps = Physics2D.OverlapCircleAll(position, 0.05f); //uses circle rather than just collider which is diff

        foreach (Collider2D other in overlaps)
        {
            if (other.gameObject == owner && Time.time < spawnTime + ownerIgnoreTime)
                continue;

            ChaseEnemyHealth enemy = other.GetComponent<ChaseEnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(1);
                return;
            }

            RangedEnemyHealth enemy2 = other.GetComponent<RangedEnemyHealth>();
            if (enemy2 != null)
            {
                enemy2.TakeDamage(1);
                return;
            }

            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(1);
                return;
            }

            IArrowHittable hittable = other.GetComponent<IArrowHittable>();
            if (hittable != null)
            {
                hittable.OnArrowHit();
            }
        }
    }
}