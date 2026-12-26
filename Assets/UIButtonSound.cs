using UnityEngine;

public class UIButtonSound : MonoBehaviour //plays sound for ui buttons
{
    [SerializeField] private AudioClip clickSound;

    public void PlaySound()
    {
        AudioSource.PlayClipAtPoint(clickSound, Camera.main.transform.position);
    }
}
