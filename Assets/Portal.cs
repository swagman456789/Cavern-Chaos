using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Portal : MonoBehaviour
{
    public Slider coinSlider;
    public int coinsRequired = 10;

    public GameObject textBox;
    public string nextScene;

    public GameObject levelCompletePanel; //normal
    public GameObject timeAttackCompletePanel; //time attack

    private bool playerInRange;

    [SerializeField] private AudioClip levelCompleteSound; //sounds
    private AudioSource audioSource;

    public TimeAttackTimer timer; //timer for time attack mode. turn it off when level complete if need be

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (textBox != null)
            {
                textBox.SetActive(true);
            }
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (!playerInRange)
            return;

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (coinSlider.value >= coinsRequired)
            {
                CompleteLevel(); 
            }
            else
            {
                Debug.Log("Not enough coins!");
            }
        }
    }

    void CompleteLevel()
    {
        if (levelCompleteSound != null)
        {
            AudioSource.PlayClipAtPoint(levelCompleteSound, Camera.main.transform.position); //play sound
        }

        if (GameMode.isTimeAttack && timer != null)
        {
            timer.StopTimer();

            float finalTime = timer.GetTime();
            string levelName = SceneManager.GetActiveScene().name;

            TimeAttackLeaderboard.SaveTime(levelName, finalTime);

            timeAttackCompletePanel.SetActive(true); ////time attack panel
        }
        else
        {
            levelCompletePanel.SetActive(true); //normal panel
        }

        if (textBox != null)
            textBox.SetActive(false);

        Time.timeScale = 0f; //freeze game in background
    }

    public void LoadNextLevel() //load next stage
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nextScene);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (textBox != null)
            {
                textBox.SetActive(false);
            }
        }
    }
}