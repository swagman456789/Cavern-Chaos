using UnityEngine;

public class ChaseEnemy : MonoBehaviour
{
    public Transform player; //parameters for basic enemies that chase players
    public float jumpHeight = 2f; //LOOK HERE
    public float speed = 2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    public bool isGrounded;
    public bool jumpChoice;

    //Animation
    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    // Update is called once per frame
    void Update()
    {
        //player on ground
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, 1f, groundLayer);
        float direction = Mathf.Sign(player.position.x - transform.position.x); //direction
        if (direction > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (direction < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }

        bool isPlayerAbove = Physics2D.Raycast(transform.position, Vector2.up, 3f, 1 << player.gameObject.layer); //checks if player is above

        if(isGrounded == true) //chase
        {
            rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);

            RaycastHit2D isGround = Physics2D.Raycast(transform.position, new Vector2(direction, 0),2f, groundLayer); //checks if there is ground LOOK HERE
            RaycastHit2D hole = Physics2D.Raycast(transform.position + new Vector3(direction, 0, 0), Vector2.down, 2f, groundLayer); //checks if there is a gole
            RaycastHit2D platformUp = Physics2D.Raycast(transform.position, Vector2.up, 3f, groundLayer); //checks if there is somewhere to jump above

            if(!isGround.collider && !hole.collider)
            {
                jumpChoice = true; //jumps if condition met
            } else if(isPlayerAbove && platformUp.collider)
            {
                jumpChoice = true;
            }
        }

        if (animator != null) //update move animation
        {
            animator.SetFloat("magnitude", Mathf.Abs(rb.linearVelocity.x));
        }

    }

    private void FixedUpdate() //reset jump if on the ground
    {
        if(isGrounded && jumpChoice)
        {
            jumpChoice = false;
            Vector2 direction = (player.position - transform.position).normalized;
            Vector2 jumpDirection = direction * jumpHeight;
            rb.AddForce(new Vector2(jumpDirection.x, jumpHeight),ForceMode2D.Impulse);
        }
    }
}
