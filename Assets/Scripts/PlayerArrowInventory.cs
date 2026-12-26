using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerArrowInventory : MonoBehaviour
{
    //select
    public ArrowType currentArrow = ArrowType.Normal;

    //tracks what the player has unlocked
    private HashSet<ArrowType> unlocked = new HashSet<ArrowType>();

    void Awake()
    {
        unlocked.Add(ArrowType.Normal); //always available
    }

    public bool HasArrow(ArrowType type)
    {
        return unlocked.Contains(type);
    }

    public void UnlockArrow(ArrowType type, bool autoEquip = true)
    {
        unlocked.Add(type);

        if (autoEquip)
        {
            currentArrow = type;
        }
    }
    public void SwitchArrow(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        List<ArrowType> cycle = new List<ArrowType>();

        cycle.Add(ArrowType.Normal); //first

        if (HasArrow(ArrowType.Grapple))
            cycle.Add(ArrowType.Grapple);

        if (HasArrow(ArrowType.Bounce))
            cycle.Add(ArrowType.Bounce);

        if (HasArrow(ArrowType.Bomb))
            cycle.Add(ArrowType.Bomb);

        int index = cycle.IndexOf(currentArrow);

        index = (index + 1) % cycle.Count;

        currentArrow = cycle[index];
    }
}
