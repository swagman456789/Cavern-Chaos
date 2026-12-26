using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 1; //start at one. maybe let the player get more later?
    private int currentHealth;
    private bool dead;
    private Animator animator;

    public AudioClip playerHitSound;
    private AudioSource audioSource;


    private SpriteRenderer spriteRenderer;
    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
    }

    public void TakeDamage(int damage) //take damage
    {
        currentHealth = currentHealth - damage;
        StartCoroutine(red());

        audioSource.PlayOneShot(playerHitSound);

        if (currentHealth <= 0 && !dead)
        {
            if (animator != null)
            {
                animator.SetTrigger("die");
            }

            dead = true;

            if (GameMode.isTimeAttack)
            {
                HandleTimeAttackDeath();
            }
            else
            {
                StartCoroutine(Respawn());
            }
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        ChaseEnemy enemy = collision.GetComponent<ChaseEnemy>(); //if enemy hits run take damage
        if(enemy == true)
        {
            TakeDamage(1);
            //StartCoroutine(red());
        }

        Trap trap = collision.GetComponent<Trap>(); //if hit trap
        if(trap == true && trap.trapDamage > 0) //trap could be a bouncepad so that won't do damage
        {
            TakeDamage(trap.trapDamage);
            //StartCoroutine(red());
        }
    }

    private IEnumerator red()
    {
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;
    }

    private IEnumerator Respawn() //respawn player
    {
        yield return new WaitForSeconds(0.5f);
        transform.position = CheckpointManager.instance.GetCheckpoint();
        currentHealth = maxHealth;
        dead = false;
        animator.ResetTrigger("die");

    }

    [System.Obsolete]
    void HandleTimeAttackDeath()
    {
        Time.timeScale = 0f; //music for death

        LevelMusic music = FindObjectOfType<LevelMusic>();
        if (music != null)
        {
            music.PlayDeathMusic();
        }

        TimeAttackDeath deathUI = FindObjectOfType<TimeAttackDeath>();
        if (deathUI != null)
        {
            deathUI.ShowDeathScreen();
        }
    }
}
