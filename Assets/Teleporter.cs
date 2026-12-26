using UnityEngine;

public class Teleporter : MonoBehaviour
{
    public Transform destination;

    public bool isActive = false;
    private bool canTeleport = true;
    private SpriteRenderer sr;
    private Collider2D col;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        UpdateVisual();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) //active on switch shot
        {
            return;
        }

        if (other.CompareTag("Player") && canTeleport)
        {
            other.transform.position = destination.position; //teleport player

            Teleporter destTeleporter = destination.GetComponent<Teleporter>();
            if (destTeleporter != null)
            {
                destTeleporter.canTeleport = false; //wont work if no destination
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canTeleport = true; //allows player to teleport
        }
    }

    public void Activate()
    {
        isActive = true;
        UpdateVisual();
    }

    void UpdateVisual()
    {
        if (sr != null) sr.enabled = isActive;
        if (col != null) col.enabled = isActive;
    }
}