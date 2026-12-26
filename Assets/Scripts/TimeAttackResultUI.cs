using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimeAttackResultUI : MonoBehaviour
{
    public TMP_Text finalTimeText;
    public TMP_Text bestTimeText;
    public TimeAttackTimer timer;

    void OnEnable()
    {
        if (!GameMode.isTimeAttack || timer == null)
            return;

        float finalTime = timer.GetTime();

        string levelName = SceneManager.GetActiveScene().name;
        float bestTime = TimeAttackLeaderboard.GetBestTime(levelName);

        finalTimeText.text = "Time: " + FormatTime(finalTime);
        bestTimeText.text = "Best: " + FormatTime(bestTime);
    }

    string FormatTime(float time)
    {
        if (time < 0)
            return "--:--:--";

        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time * 100f) % 100f);

        return minutes.ToString("00") + ":" +
               seconds.ToString("00") + ":" +
               milliseconds.ToString("00");
    }
}