using UnityEngine;

public class Trap : MonoBehaviour //script handles both spikes and bounce pads
{
    public float BounceHeight = 10f;
    public int trapDamage = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) //player bounce
        {
            HandlePlayerBounce(collision.gameObject);
        }
        
    }

    private void HandlePlayerBounce(GameObject player)
    {
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if(rb)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f); //resets velocity
            rb.AddForce(Vector2.up * BounceHeight, ForceMode2D.Impulse);
        }
    }
}
