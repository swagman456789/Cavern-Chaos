using UnityEngine;

public class ArrowProjectile : MonoBehaviour
{
    public LayerMask stickLayers;  //where arrow will stick
    public LayerMask damageLayers; //enemies

    public float destroyAfterHitDelay = 1.0f;

    private Rigidbody2D rb; //rigidbody
    private Collider2D col; 
    private bool stuck;
    private GameObject owner;
    private float ownerIgnoreTime = 0.1f; //time where the arrow won't hurt the owner
    private float spawnTime;

    [SerializeField] private AudioClip hitSound;
    private AudioSource audioSource;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();
    }

    public void Launch(Vector2 direction, float speed, GameObject ownerObject) //arrow launch
    {
        owner = ownerObject; //will b player or enemy
        spawnTime = Time.time;

        rb.bodyType = RigidbodyType2D.Dynamic; 
        rb.linearVelocity = direction.normalized * speed; //velocity of arrow
    }

    void OnTriggerEnter2D(Collider2D other) //hit
    {   
        if (stuck)
        {
            return;
        }


        if (other.gameObject == owner && Time.time < spawnTime + ownerIgnoreTime)
            return;

        ChaseEnemyHealth enemy = other.GetComponent<ChaseEnemyHealth>();
        if (enemy != null)
        {
            enemy.TakeDamage(1);
            //StickInto(other.transform);
            return;
        }

        RangedEnemyHealth enemy2 = other.GetComponent<RangedEnemyHealth>();
        if (enemy2 != null)
        {
            enemy2.TakeDamage(1);
            return; //?
        }

        PlayerHealth player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(1);
            StickInto(other.transform);
            return;
        }

        IArrowHittable hittable = other.GetComponent<IArrowHittable>();
        if (hittable != null)
        {
            hittable.OnArrowHit();
        }


        if (((1 << other.gameObject.layer) & damageLayers) != 0) //dmg enemies
        {
            StickInto(other.transform);
            return;
        }

        if (((1 << other.gameObject.layer) & stickLayers) != 0) //stick into walls + floor
        {
            StickInto(other.transform);
        }
    }

    void StickInto(Transform hit)
    {
        if (hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }

        stuck = true;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;

        transform.parent = hit;

        Destroy(gameObject, destroyAfterHitDelay);
    }
}
