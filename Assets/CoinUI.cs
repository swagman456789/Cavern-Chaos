using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CoinUI : MonoBehaviour
{
    public Slider coinSlider; //coin slider ui
    public TMP_Text coinText;

    public int coinValue = 5;
    public int coinsRequired = 50;

    void Update()
    {
        int coinsCollected = Mathf.FloorToInt(coinSlider.value / coinValue);
        coinText.text = "Coins: " + coinsCollected + " / " + coinsRequired; //UI
    }
}
