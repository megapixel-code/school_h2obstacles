using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private Animator transitionAnim;
    Button jouer;

    private void Start()
    {
        highScoreText.text = "Meilleur score : " + PlayerPrefs.GetInt("HighScore", 0).ToString();
        transitionAnim.SetTrigger("Debut");
    }

    private void Awake()
    {
        jouer = GameObject.Find("Play").GetComponent<Button>();
        if (jouer == null)
            Debug.LogError("Le bouton Play dans la section Main/Canvas/MainMenu n'a pas été trouvé. ");
    }
    public void PlayGame()
    {
        StartCoroutine(WaitAndLoad());
    }

    IEnumerator WaitAndLoad()
    {
        jouer.enabled = false;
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
