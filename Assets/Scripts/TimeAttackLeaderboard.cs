using UnityEngine;

public static class TimeAttackLeaderboard
{
    public static void SaveTime(string levelName, float time)
    {
        string key = "BestTime_" + levelName;

        if (PlayerPrefs.HasKey(key))
        {
            float bestTime = PlayerPrefs.GetFloat(key);

            if (time < bestTime) //only save if time is better
            {
                PlayerPrefs.SetFloat(key, time);
                Debug.Log("New Best Time!");
            }
        }
        else
        {
            PlayerPrefs.SetFloat(key, time);
            Debug.Log("First Time Set!");
        }

        PlayerPrefs.Save();
    }

    public static float GetBestTime(string levelName)
    {
        string key = "BestTime_" + levelName;

        if (PlayerPrefs.HasKey(key))
        {
            return PlayerPrefs.GetFloat(key);
        }

        return -1f; //no time yet
    }
}