using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Toggle fullscreenToggle;
    [SerializeField] private GameObject timeAttackPanel;
    [SerializeField] private GameObject tutorialPanel;

    void Start()
    {
        float volume = PlayerPrefs.GetFloat("volume", 1f);
        int fullscreen = PlayerPrefs.GetInt("fullscreen", 1);

        volumeSlider.value = volume;
        fullscreenToggle.isOn = fullscreen == 1;

        AudioListener.volume = volume;
        Screen.fullScreen = fullscreen == 1;
    }

    public void PlayGame() //loads campaign mode
    {
        GameMode.isTimeAttack = false;
        SceneManager.LoadScene(1);
    }

    public void StartTimeAttack(string sceneName) //loads time attack mode
    {
        GameMode.isTimeAttack = true;
        SceneManager.LoadScene(sceneName);
    }

    public void OpenTimeAttackMenu()
    {
        timeAttackPanel.SetActive(true);
    }

    public void CloseTimeAttackMenu()
    {
        timeAttackPanel.SetActive(false);
    }

    public void OpenSettings()
    {
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
    }

    public void OpenTutorialMenu()
    {
        tutorialPanel.SetActive(true);
    }

    public void CloseTutorialMenu()
    {
        tutorialPanel.SetActive(false);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("volume", value);
    }

    public void SetFullscreen(bool value)
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetInt("fullscreen", value ? 1 : 0);
    }
}