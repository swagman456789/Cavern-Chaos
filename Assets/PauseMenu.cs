using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour //similar to main menu just allows for pausing as well
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;

    [SerializeField] private Slider volumeSlider;        
    [SerializeField] private Toggle fullscreenToggle;    

    private bool isPaused;

    void Start()
    {
        float volume = PlayerPrefs.GetFloat("volume", 1f);
        int fullscreen = PlayerPrefs.GetInt("fullscreen", 1);

        volumeSlider.value = volume;
        fullscreenToggle.isOn = fullscreen == 1;

        AudioListener.volume = volume;
        Screen.fullScreen = fullscreen == 1;
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        if (!context.performed)
            return;

        if (settingsPanel.activeSelf)
        {
            CloseSettings();
            return;
        }

        if (isPaused)
            Resume();
        else
            Pause();
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void OpenSettings()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void SetVolume(float value) //volume for settings
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("volume", value);
    }

    public void SetFullscreen(bool value) //full screen
    {
        Screen.fullScreen = value;
        PlayerPrefs.SetInt("fullscreen", value ? 1 : 0);
    }
}