using UnityEngine;

public class GrappleArrowProjectile : MonoBehaviour
{
    public LayerMask grappleLayers; //layers that can be grappled to (grapple specific or all walls/ground depends on levels etc)
    public float destroyAfterHitDelay = 0.5f;

    private Rigidbody2D rb;
    private Collider2D col;

    private bool stuck;
    private GameObject owner;
    private PlayerGrapple ownerGrapple;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    public void Launch(Vector2 direction, float speed, GameObject ownerObject)
    {
        owner = ownerObject; //player
        ownerGrapple = owner.GetComponent<PlayerGrapple>();

        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.linearVelocity = direction.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (stuck) {
            return;
            }
        if (other.gameObject == owner)
        {
            return;
        }

        //grapple on grappleable layers
        if (((1 << other.gameObject.layer) & grappleLayers) == 0)
        {
            return;
        }

        Stick(other.transform);

        if (ownerGrapple != null)
        {
            Vector2 grapplePoint = other.ClosestPoint(transform.position);
            ownerGrapple.StartGrapple(grapplePoint);
        }

    }

    void Stick(Transform hit)
    {
        stuck = true;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;

        transform.parent = hit;

        Destroy(gameObject, destroyAfterHitDelay);
    }
}
