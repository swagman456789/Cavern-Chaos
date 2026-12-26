using UnityEngine;

public class ArrowExplosive : MonoBehaviour
{
    public float speed = 20f;
    public float explosionRadius = 1.5f;
    public GameObject explosionEffect;

    private Rigidbody2D rb;
    private bool exploded;

    private GameObject owner;
    private float spawnTime;
    private float ownerIgnoreTime = 0.1f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Launch(Vector2 direction, float speedValue, GameObject ownerObject)
    {
        owner = ownerObject;
        spawnTime = Time.time;

        rb.linearVelocity = direction.normalized * speedValue;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Collider2D arrowCol = GetComponent<Collider2D>(); //ignore player hitboxes to prevent any pushback
        Collider2D[] playerCols = owner.GetComponentsInChildren<Collider2D>();

        foreach (var col in playerCols)
        {
            Physics2D.IgnoreCollision(arrowCol, col);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (exploded) return;

        if (collision.transform.root.gameObject == owner && //prevent immediate explosion in the face
            Time.time < spawnTime + ownerIgnoreTime)
        {
            return;
        }

        Vector2 hitPoint = collision.GetContact(0).point;
        Explode(hitPoint);
    }

    void Explode(Vector2 position)
    {
        bool ownerIsEnemy = owner.GetComponent<RangedEnemy>() != null; //check if player or enemy is shooting the arrow

        if (exploded) return;
        exploded = true;

        Debug.Log("Kaboom");

        if (explosionEffect != null)
        {
            GameObject fx = Instantiate(explosionEffect, position, Quaternion.identity);
            Destroy(fx, 2f); //prevents editor clutter as effects pile up
        }

        Collider2D[] overlaps = Physics2D.OverlapCircleAll(position, explosionRadius);

        foreach (Collider2D other in overlaps)
        {
            Debug.Log("Explosion hit: " + other.name);

            if (ownerIsEnemy && other.transform.root.gameObject == owner)
            {
                continue;
            }

            ChaseEnemyHealth enemy = other.GetComponent<ChaseEnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(1);
                continue;
            }

            RangedEnemyHealth enemy2 = other.GetComponent<RangedEnemyHealth>();
            if (enemy2 != null)
            {
                enemy2.TakeDamage(1);
                continue;
            }

            PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(1);
                continue;
            }

            IArrowHittable hittable = other.GetComponent<IArrowHittable>();
            if (hittable != null)
            {
                hittable.OnArrowHit();
            }

            BreakableWall wall = other.GetComponent<BreakableWall>();
            if (wall != null)
            {
                wall.Break();
            }

            BombBreakableWall bombWall = other.GetComponent<BombBreakableWall>();
            if (bombWall != null)
            {
                bombWall.Break();
            }
        }

        Destroy(gameObject);
    }
}