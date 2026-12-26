using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ArrowPickup : MonoBehaviour
{
    [Header("Unlock")]
    public ArrowType arrowToUnlock = ArrowType.Grapple;
    public bool autoEquipOnPickup = true;

    [Header("Behaviour")]
    public bool destroyOnPickup = true;

    private void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerArrowInventory inv = other.GetComponent<PlayerArrowInventory>();
        if (inv == null) return;

        inv.UnlockArrow(arrowToUnlock, autoEquipOnPickup);

        if (destroyOnPickup)
        {
            Destroy(gameObject);
        }
    }
}
