using UnityEngine;

public class ChaseEnemyHealth : MonoBehaviour
{
    public int maxHealth = 1; //enemy health
    private int currentHealth;
    private Animator animator;
    private bool dead;
    private Rigidbody2D rb;

    void Start()
    {
        currentHealth = maxHealth; //set health on start
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void TakeDamage(int amount)
    {
        if (dead == true)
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
        GetComponent<ChaseEnemy>().enabled = false; //dissables script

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