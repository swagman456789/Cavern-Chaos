using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBow : MonoBehaviour
{
    [SerializeField] private Transform firePoint; //arrpw fires from here
    [SerializeField] private GameObject normalArrowPrefab;
    [SerializeField] private GameObject grappleArrowPrefab;
    [SerializeField] private GameObject bounceArrowPrefab;
    [SerializeField] private GameObject bombArrowPrefab;


    [SerializeField] private float arrowSpeed = 22f;
    [SerializeField] private float fireCooldown = 0.18f;

    //used to show player aiming
    [SerializeField] private Transform aimIndicator;
    [SerializeField] private SpriteRenderer aimSprite;

    [SerializeField] private AudioClip shootSound; //sounds
    private AudioSource audioSource;

    private Vector2 aimInput;

    private float lastFireTime;
    private PlayerMovement move;

    private PlayerArrowInventory inventory;


    void Awake()
    {
        move = GetComponent<PlayerMovement>();
        inventory = GetComponent<PlayerArrowInventory>();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        UpdateAimIndicator();
    }

    private void UpdateAimIndicator() //shows aim sprite (arrow)
    {
        Vector2 dir = GetSnappedAimFrontOnly();
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f; //sprite upwards so turn right
        aimIndicator.rotation = Quaternion.Euler(0f, 0f, angle);

        if (aimInput.sqrMagnitude < 0.01f) //when not moving hide it. sqrd length of vector? not sure why this works fully but it does
        {
            aimSprite.enabled = false;
            return;
        }
        else
        {
            aimSprite.enabled = true;
        }
    }

    public void Aim(InputAction.CallbackContext context)
    {
        aimInput = context.ReadValue<Vector2>();
    }

    public void Shoot(InputAction.CallbackContext context)
    {
        if (!context.performed)
        {
            return;
        }
        if (firePoint == null || normalArrowPrefab == null)
        {
            return;
        }
        if (Time.time < lastFireTime + fireCooldown)
        {
            return;
        }

        Vector2 dir = GetSnappedAimFrontOnly();
        FireArrow(dir);

        lastFireTime = Time.time;
    }

    private GameObject GetCurrentArrowPrefab() //get current arrow
    {
        if (inventory == null)
        {
            return normalArrowPrefab; //normal by default
        }

        if (inventory.currentArrow == ArrowType.Grapple)
        {
            if (inventory.HasArrow(ArrowType.Grapple) && grappleArrowPrefab != null)

            {
                return grappleArrowPrefab;
            }
        }

        if (inventory.currentArrow == ArrowType.Bounce)
        {
            if (inventory.HasArrow(ArrowType.Bounce) && bounceArrowPrefab != null)
            {
                return bounceArrowPrefab;
            }
        }

        if (inventory.currentArrow == ArrowType.Bomb)
        {
            if (inventory.HasArrow(ArrowType.Bomb) && bombArrowPrefab != null)
            {
                return bombArrowPrefab;
            }
        }

        return normalArrowPrefab; //normal by default if nothing else selected
    }



    private Vector2 GetSnappedAimFrontOnly() //only shoot in directions faced (not behind)
    {
        float facingX = (move != null && move.isFacingRight) ? 1f : -1f;

        Vector2 raw = aimInput; //shoot forwar on default
        if (raw.sqrMagnitude < 0.01f)
        {
            return new Vector2(facingX, 0f);
        }

        raw = raw.normalized;

        float x = Mathf.Round(raw.x); //8
        float y = Mathf.Round(raw.y);

        if (x != 0f && Mathf.Sign(x) != Mathf.Sign(facingX)) //clamp forward
        {
            if (Mathf.Abs(raw.y) > 0.5f)
            {
                x = 0f;
            }
            else
            {
                x = facingX;
            }
        }

        if (x != 0f)
        {
            x = facingX; //no backwards diag
        }

        if (x == 0f && y == 0f)
        {
            x = facingX; //no 0
        }

        return new Vector2(x, y).normalized;
    }

    private void FireArrow(Vector2 dir)
    {
        GameObject prefab = GetCurrentArrowPrefab();
        if (prefab == null)
        {
            return;
        }

        GameObject obj = Instantiate(prefab, firePoint.position, Quaternion.identity);

        if (shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }


        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg; //initial angle
        obj.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        ArrowProjectile normal = obj.GetComponent<ArrowProjectile>();
        if (normal != null)
        {
            normal.Launch(dir, arrowSpeed, gameObject); //normal arrow
            return;
        }

        GrappleArrowProjectile grapple = obj.GetComponent<GrappleArrowProjectile>();
        if (grapple != null)
        {
            grapple.Launch(dir, arrowSpeed, gameObject); //grapple arrow
            return;
        } //future arrows

        BounceArrowProjectile bounce = obj.GetComponent<BounceArrowProjectile>();
        if (bounce != null) //bounce arrows
        {
            bounce.Launch(dir, arrowSpeed, gameObject);
            return;
        }

        ArrowExplosive bomb = obj.GetComponent<ArrowExplosive>();
        if (bomb != null) //bomb arrows
        {
            bomb.Launch(dir, arrowSpeed, gameObject);
            return;
        }
    }

    public void SetArrowSpeed(float newSpeed) => arrowSpeed = newSpeed;
}
