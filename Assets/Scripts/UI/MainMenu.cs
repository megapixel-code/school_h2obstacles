using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Animator transitionAnim;

    private void Start()
    {
        highScoreText.text = "Meilleur score : " + PlayerPrefs.GetInt("HighScore", 0).ToString();
        transitionAnim.SetTrigger("Debut");
    }

    public void PlayGame()
    {
        StartCoroutine(WaitAndLoad());
    }

    IEnumerator WaitAndLoad()
    {
        transitionAnim.SetTrigger("Fin");
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadSceneAsync(1);
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("Menu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void Reset()
    {
        PlayerPrefs.SetInt("HighScore", 0);
        highScoreText.text = "Meilleur score : " + PlayerPrefs.GetInt("HighScore", 0).ToString();
    }
}
