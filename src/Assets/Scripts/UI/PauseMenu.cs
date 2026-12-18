using System.Collections;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public GameObject pausePanel;
    public GameObject gameOverMenu;
    public GameObject settingsMenu;
    public TextMeshProUGUI countdownText;
    public static bool isPaused;
    public static bool isResuming;
    public static bool isRestarting;
    private Coroutine _resumeCoroutine;
    AudioManagerGame audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManagerGame>();
    }

    private void Start()
    {
        pauseMenu.SetActive(false);
        countdownText.gameObject.SetActive(false);

        if (isRestarting)
        {
            isRestarting = false;
            isResuming = true;
            Time.timeScale = 0f;
            countdownText.gameObject.SetActive(true);
            _resumeCoroutine = StartCoroutine(ResumeAfterDelay(2));
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isResuming)
            {
                StopCoroutine(_resumeCoroutine);

                countdownText.gameObject.SetActive(false);

                isResuming = false;

                Pause();
            }
            else
            {
                if (!isPaused)
                {
                    Pause();
                }
                else
                {
                    Resume();
                }
            }
        }
    }

    public void Restart() // Recommance avec Tutoriel
    {
        gameOverMenu.SetActive(false);

        Time.timeScale = 1f;
        Destroy(GameManager.instance);
        SceneManager.LoadSceneAsync(1);
    }

    public void Retry() // Recommance sans Tutoriel
    {
        gameOverMenu.SetActive(false);

        GameManager.restart = true;
        isRestarting = true;

        Destroy(GameManager.instance);
        SceneManager.LoadSceneAsync(1);
    }

    public void Resume()
    {
        if (isResuming)
        {
            return;
        }

        isResuming = true;

        countdownText.gameObject.SetActive(true);
        _resumeCoroutine = StartCoroutine(ResumeAfterDelay(3));
    }

    IEnumerator ResumeAfterDelay(int seconds)
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(false);
        pausePanel.SetActive(true);

        for (int i = seconds; i > 0; i--)
        {
            countdownText.text = i.ToString();
            audioManager.PlaySFX(audioManager.select);
            yield return new WaitForSecondsRealtime(1);
        }

        Time.timeScale = 1f;
        isPaused = false;
        countdownText.gameObject.SetActive(false);
        isResuming = false;
    }

    public void Pause()
    {
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void GameOver()
    {
        gameOverMenu.SetActive(true);
        Destroy(GameManager.instance);
        Time.timeScale = 0f;
        isPaused = true;
        audioManager.PlaySFX(audioManager.game_over);
    }

    public void Quit()
    {
        pauseMenu.SetActive(false);
        SceneManager.LoadScene("Menu");
        Destroy(GameManager.instance);
        Time.timeScale = 1f;
        isPaused = false;
    }
}
