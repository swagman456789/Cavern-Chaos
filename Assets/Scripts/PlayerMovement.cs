using UnityEngine;
using UnityEngine.InputSystem; //uses input system so we can register inputs

public class PlayerMovement : MonoBehaviour
{
    //movement
    private Rigidbody2D rb; //rigidbody kept private
    public bool isFacingRight = true;
    public float speed = 5f; //default speed
    private float horizontalMovement;

    //crouching
    public bool isCrouching;
    public Transform firePoint;

    private Vector3 firePointStandingPos;
    public Vector3 firePointCrouchOffset = new Vector3(0, -0.5f, 0);
    public BoxCollider2D playerCollider;

    private Vector2 standingColliderSize; //player hitboxes which change depending on crouching or standing (stored so we can get them later)
    private Vector2 standingColliderOffset;
    public Vector2 crouchingColliderSize = new Vector2(0.9f, 1f);
    public Vector2 crouchingColliderOffset = new Vector2(0f, -0.5f);

    //animation
    public Animator animator;

    //jumping
    public float jump = 10f;
    public int maxJumps = 2; //allows double jump (can be changed later for mre jumps)
    private int jumpsRemaining; //track jumps
    public bool isGrounded;

    //ground check
    public Transform groundCheckPosition;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask checkGroundLayer;

    //ceiling check
    public Transform ceilingCheckPosition;
    public Vector2 ceilingCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask checkCeilingLayer;

    //wall check
    public Transform wallCheckPosition;
    public Vector2 wallCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask checkWallLayer;

    //gravity
    public float gravity = 2f; //adjustabtle gravity (diff levels?)
    public float maxFallSpeed = 18f;
    public float fallSpeedMultiplyer = 1.1f;

    //wall interactions
    public float wallSlideSpeed = 2f;
    public bool isWallSliding;
    public bool isWallJumping;
    public float wallJumpDirection;
    public float wallJumpTime = 0.5f;
    public float wallJumpTimer;
    public Vector2 wallJumpPower = new Vector2(5f, 10f);

    //grapple arrow
    private PlayerGrapple grapple;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>(); //getter
        animator = GetComponent<Animator>();
        grapple = GetComponent<PlayerGrapple>();

        firePointStandingPos = firePoint.localPosition;
        standingColliderSize = playerCollider.size;
        standingColliderOffset = playerCollider.offset;

    }

    void FixedUpdate()
    {
        GroundCheck(); //check if we are touching the ground every update
        Gravity(); //update graavity values
        WallSide(); //check if sliding on a wall
        WallJumpCheck(); //check wall jump

        if (grapple != null && grapple.IsGrappling())
        {
            animator.SetFloat("yVelocity", rb.linearVelocity.y); //animations for grappling
            animator.SetFloat("magnitude", rb.linearVelocity.magnitude);
            animator.SetBool("isWallSliding", false);
            animator.SetBool("isCrouching", isCrouching);
            return;
        }


        // (isWallJumping && Mathf.Abs(horizontalMovement) > 0.5f) //Speed up wall jumps if wanted
        //{
        //EndWallJump();
        //}


        if (!isWallJumping && !isCrouching)
        {
            rb.linearVelocity = new Vector2(horizontalMovement * speed, rb.linearVelocity.y); //move uses speed to calculate new x position. y kept same
            Flip();//update sprite direction
        }

        if (isCrouching) //slows the player down and allows sliding
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.9f, rb.linearVelocity.y);
        }

        animator.SetFloat("yVelocity", rb.linearVelocity.y); //animations normally (not walljumping)
        animator.SetFloat("magnitude", rb.linearVelocity.magnitude);
        animator.SetBool("isWallSliding", isWallSliding);
        animator.SetBool("isCrouching", isCrouching);

        if (isCrouching == true) //check if player is crouching
        {
            firePoint.localPosition = firePointStandingPos + firePointCrouchOffset; 

            playerCollider.size = crouchingColliderSize; //change to crouch collider
            playerCollider.offset = crouchingColliderOffset;
        }
        else
        {
            firePoint.localPosition = firePointStandingPos;

            playerCollider.size = standingColliderSize; //change to standing collider
            playerCollider.offset = standingColliderOffset;
        }
    }

    public void Gravity()
    {
        if(rb.linearVelocity.y < 0)
        {
            rb.gravityScale = gravity * fallSpeedMultiplyer; //falling speed up
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -maxFallSpeed)); //cannot exceed max fall speed
        } else
        {
            rb.gravityScale = gravity; //if not moving on y, set gravity to base
        }
    }

    public void WallSide()
    {
        if(isGrounded == false && WallCheck() == true && horizontalMovement != 0)
        {
            isWallSliding = true;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Max(rb.linearVelocity.y, -wallSlideSpeed)); //slow speed on wall
        } else
        {
            isWallSliding = false;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
    }

    public void Crouch(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            isCrouching = true;
            animator.SetBool("isCrouching", true); //crouching instant like jump
        }

        if (context.canceled)
        {
            if (!CeilingCheck()) //checks ceiling above to see if player can stand
            {
                isCrouching = false;
                animator.SetBool("isCrouching", false);
            }
        }
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (grapple != null && grapple.IsGrappling())
            {
                grapple.StopGrapple(); //stops grapple
            }
        }

        if (jumpsRemaining > 0) {
            if (context.performed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jump); //y becomes jump velocity
                jumpsRemaining = jumpsRemaining - 1;
                animator.SetTrigger("jump");
            }
            else if (context.canceled)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * 0.5f); //half jump
                jumpsRemaining = jumpsRemaining - 1;
                animator.SetTrigger("jump");
            }
        }

        if(context.performed && wallJumpTimer > 0f)
        {
            isWallJumping = true;
            rb.linearVelocity = new Vector2(wallJumpDirection * wallJumpPower.x, wallJumpPower.y);
            wallJumpTimer = 0;
            animator.SetTrigger("jump");

            if (transform.localScale.x != wallJumpDirection) //flip on wall jump
            {
                isFacingRight = !isFacingRight;
                Vector3 ls = transform.localScale;
                ls.x *= -1;
                transform.localScale = ls;
            }

            Invoke(nameof(EndWallJump), wallJumpTime + 0.1f);
        }
    }

    private void GroundCheck()
    {
        if (Physics2D.OverlapBox(groundCheckPosition.position, groundCheckSize, 0, checkGroundLayer)) //checks if the ground is hit
        {
            jumpsRemaining = maxJumps; //if so gives the player their jumps back
            isGrounded = true;
        } else
        {
            isGrounded = false;
        }
    }

    private bool CeilingCheck()
    {
        return Physics2D.OverlapBox(ceilingCheckPosition.position, ceilingCheckSize, 0, checkCeilingLayer);
    }

    private bool WallCheck()
    {
        return Physics2D.OverlapBox(wallCheckPosition.position, wallCheckSize, 0, checkWallLayer); //checks if collision with a wall
    }

    public void Flip() //flip char sprite
    {
        if(isFacingRight && horizontalMovement < 0 || !isFacingRight && horizontalMovement > 0)
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1;
            transform.localScale = ls;
        }
    }

    private void WallJumpCheck()
    {
        if(isWallSliding)
        {
            isWallJumping = false;
            wallJumpDirection = -transform.localScale.x; //jump opposite way
            wallJumpTimer = wallJumpTime;

            CancelInvoke(nameof(EndWallJump));
        } else if (wallJumpTimer >0f)
        {
            wallJumpTimer -= Time.deltaTime;
        }
    }

    private void EndWallJump()
    {
        isWallJumping = false;
    }

    public void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPosition.position, groundCheckSize);

        Gizmos.color = Color.gray;
        Gizmos.DrawWireCube(wallCheckPosition.position, wallCheckSize);
    }

}
