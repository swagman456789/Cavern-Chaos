using UnityEngine; //copy of ChaseEnemyHealth fn

public class RangedEnemyHealth : MonoBehaviour //not fully needed right now? just allows for changing later if archers are dif
{
    public int maxHealth = 1; //enemy health
    private int currentHealth;
    private bool dead;
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int amount)
    {
        if (dead)
        {
            return;
        }

        currentHealth = currentHealth - amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        rb.linearVelocity = Vector2.zero; //stop movement
        rb.bodyType = RigidbodyType2D.Kinematic;
        GetComponent<RangedEnemy>().enabled = false; //dissables script

        dead = true;

        if (animator != null)
        {
            animator.SetTrigger("die");
        }

        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

        Destroy(gameObject, 1f); //destroy after deathanimation
    }
}
