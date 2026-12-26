using UnityEngine;
using UnityEngine.UI;

public class GameLogic : MonoBehaviour
{
    int progress;
    public Slider slider; //slider from ui

    void Start()
    {
        progress = 0;
        slider.value = 0;
        Coins.OnCoinCollect += IncreaseProgress; //increase bar when coins are grabbed
    }

    void IncreaseProgress(int num)
    {
        progress = progress + num;
        slider.value = progress;

        if(progress >= 100) //checks if enough coins have been collected to complete the level
        {

        }
    }

    void Update()
    {

    }
}
