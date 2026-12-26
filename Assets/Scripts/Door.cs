using UnityEngine;

public class Door : MonoBehaviour
{
    public void OpenDoor()
    {
        gameObject.SetActive(false); //makes door object disappear
    }
}