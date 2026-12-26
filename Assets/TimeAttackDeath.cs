using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeAttackDeath : MonoBehaviour
{
    public GameObject deathPanel;

    public void ShowDeathScreen()
    {
        if (!GameMode.isTimeAttack)
            return;

        deathPanel.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}