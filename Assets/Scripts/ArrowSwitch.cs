using UnityEngine;

public class ArrowSwitch : MonoBehaviour, IArrowHittable
{
    public Door doorToOpen;
    public Teleporter[] teleporters; //Door and teleporters

    private bool activated;

    public void OnArrowHit()
    {
        if (activated)
        {
            return;
        }

        activated = true;

        if (doorToOpen != null) //opens doors
        {
            doorToOpen.OpenDoor();
        }

        foreach (Teleporter t in teleporters) //if there are teleporters on the switch, activate those as well
        {
            if (t != null)
            {
                t.Activate();
            }
        }
    }
}