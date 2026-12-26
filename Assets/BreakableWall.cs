using UnityEngine;

public class BreakableWall : MonoBehaviour
{
    public GameObject breakEffect;
    public float chainBreakRadius = 1.1f; //used to break walls next to this one (prevents player from having to shoot several walls for secrets

    private bool isBreaking = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Arrow"))
        {
            Destroy(other.gameObject);
            Break();
        }
    }

    public void Break()
    {
        if (isBreaking)
        {
            return; //break next wall
        }

        isBreaking = true;

        if (breakEffect != null)
        {
            Instantiate(breakEffect, transform.position, Quaternion.identity);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, chainBreakRadius);

        foreach (Collider2D hit in hits) //loop for each connected wall
        {
            BreakableWall otherWall = hit.GetComponent<BreakableWall>();

            if (otherWall != null && otherWall != this)
            {
                otherWall.Break();
            }
        }

        Destroy(gameObject); //destory walls
    }
}