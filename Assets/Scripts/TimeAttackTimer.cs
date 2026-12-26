using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TimeAttackTimer : MonoBehaviour
{
    public TMP_Text timerText;

    private float time;
    private bool running;

    void Start()
    {
        if (GameMode.isTimeAttack)
        {
            running = true;
            time = 0f;
        }
        else
        {
            gameObject.SetActive(false); //hide if not in time attack mode
        }
    }

    void Update()
    {
        if (!running)
        {
            return;
        }

        time += Time.deltaTime;
        UpdateUI();
    }

    void UpdateUI()
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        int milliseconds = Mathf.FloorToInt((time * 100f) % 100f);

        timerText.text = minutes.ToString("00") + ":" +
                         seconds.ToString("00") + ":" +
                         milliseconds.ToString("00");
    }


    public float GetTime()
    {
        return time;
    }

    public void StopTimer()
    {
        running = false;
    }
}