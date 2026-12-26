using UnityEngine;
using TMPro;

public class TimeAttackLevelButton : MonoBehaviour
{
    public string levelName;
    public TMP_Text bestTimeText;

    void Start()
    {
        float bestTime = TimeAttackLeaderboard.GetBestTime(levelName);

        if (bestTime < 0)
        {
            bestTimeText.text = "--:--:--";
            return;
        }

        int minutes = Mathf.FloorToInt(bestTime / 60f);
        int seconds = Mathf.FloorToInt(bestTime % 60f);
        int milliseconds = Mathf.FloorToInt((bestTime * 100f) % 100f);

        bestTimeText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00") + ":" +
            milliseconds.ToString("00");
    }
}
