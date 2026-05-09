using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject pauseButton;

    void Start()
    {
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameManager.Instance.isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        GameManager.Instance.isPaused = true;
        pausePanel.SetActive(true);
        pauseButton.SetActive(false);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        GameManager.Instance.isPaused = false;
        pausePanel.SetActive(false);
        pauseButton.SetActive(true);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        GameManager.Instance.isPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void ToggleMute()
    {
        AudioManager.instance.ToggleMute();
    }
}