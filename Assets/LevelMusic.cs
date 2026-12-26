using UnityEngine;

public class LevelMusic : MonoBehaviour //changes music for time attack
{
    public AudioClip normalMusic;
    public AudioClip timeAttackMusic;
    public AudioClip deathMusic;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (GameMode.isTimeAttack && timeAttackMusic != null)
        {
            audioSource.clip = timeAttackMusic;
        }
        else
        {
            audioSource.clip = normalMusic;
        }

        audioSource.loop = true;
        audioSource.Play();
    }

    public void PlayDeathMusic() //death music for time attack
    {
        if (!GameMode.isTimeAttack || deathMusic == null)
            return;

        audioSource.Stop(); //stops previous audio
        audioSource.clip = deathMusic;
        audioSource.loop = false;
        audioSource.Play();
    }
}