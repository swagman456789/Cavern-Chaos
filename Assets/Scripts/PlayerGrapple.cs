using UnityEngine;

public class PlayerGrapple : MonoBehaviour
{
    //pull
    public float pullSpeed = 18f;
    public float stopDistance = 0.6f;

    public float maxGrappleTime = 1.2f; //grapple cancel
    public float stuckVelocityThreshold = 0.2f;
    public float stuckTimeToCancel = 0.15f;

    private float grappleTimer;
    private float stuckTimer;


    private Rigidbody2D rb;
    private bool grappling;
    private Vector2 targetPoint;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void StartGrapple(Vector2 point) //starts grapple point is where arrow hit
    {
        targetPoint = point;
        grappling = true;
        grappleTimer = 0f; //timers
        stuckTimer = 0f;
    }

    public void StopGrapple() //ends grapple
    {
        grappling = false;
        grappleTimer = 0f; //timers
        stuckTimer = 0f;
    }

    public bool IsGrappling() //check grappling
    {
        return grappling;
    }


    void FixedUpdate()
    {
        if (!grappling) //if not grappling ignore
        {
            return;
        }

        grappleTimer += Time.fixedDeltaTime;
        if (grappleTimer >= maxGrappleTime)
        {
            StopGrapple();
            return;
        }


        Vector2 pos = rb.position;
        Vector2 toTarget = targetPoint - pos;
        float dist = toTarget.magnitude;

        if (dist <= stopDistance)
        {
            grappling = false;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = toTarget / dist;
        rb.linearVelocity = dir * pullSpeed;

        if (rb.linearVelocity.magnitude < stuckVelocityThreshold)
        {
            stuckTimer += Time.fixedDeltaTime;
            if (stuckTimer >= stuckTimeToCancel)
            {
                StopGrapple();
            }
        }
        else
        {
            stuckTimer = 0f;
        }

    }
}
