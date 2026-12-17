using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using TMPro;
using System.Net;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject MurPrefab;

    [SerializeField] private GameObject SolideTuto;
    [SerializeField] private GameObject GazeuxTuto;
    [SerializeField] private GameObject LiquideTuto;
    [SerializeField] private GameObject MovementTuto;
    [SerializeField] private TextMeshProUGUI textTuto;
    [SerializeField] private RawImage iconeImage;
    [SerializeField] private Image moveImage;

    [SerializeField] private Texture vapeurTexture;
    [SerializeField] private Texture eauTexture;
    [SerializeField] private Texture leftTexture;

    [SerializeField] private GameObject gameOverMenu;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    public static GameManager instance;
    private bool canCreate = false;
    [SerializeField] private float animationDuration = 3f;
    [SerializeField] private float minSpeed = 1.5f;
    private float speedObstacles;
    
    private int nbObstaclesFranchis;
    [SerializeField] private TextMeshProUGUI textScore;
    private bool goodTiming;
    private bool inMarquage;
    private int combo = 0;
    [SerializeField] private TextMeshProUGUI textCombo;
    private bool erreurCol;
    [SerializeField] float maxSpeedObstacles = 3f;
    AudioManagerGame audioManager;
    public int goTuto;
    [SerializeField] private TextMeshProUGUI changeStateText;

    private int lastObstacleType = -1;

    public string currentState = "Water";

    public string currentPosition = "Middle"; 

    private void Start()
    {
        goTuto = 1;
        Tutoriel1();
    }

    public void StartGame()
    {
        speedObstacles = minSpeed;
        nbObstaclesFranchis = 0;
        goodTiming = false;
        inMarquage = false;
        erreurCol = false;
        highScoreText.text = "Meilleur score : " + PlayerPrefs.GetInt("HighScore", 0).ToString();
        canCreate = true;
        goTuto = 0;
        textTuto.text = "";
        changeStateText.text = "";
    }

    public void Tutoriel1()
    {
        // 1) Transformer de eau en glace
        string text1 = "Quand vous voyez ce type d'obstacle, croisez les bras pour vous changer en glace et briser la vitre.";
        textTuto.text = text1;
        //Faire apparaître obstacle de glace au milieu (qui ne bouge pas)
        SolideTuto.SetActive(true);
    }

    public void Tutoriel2()
    {
        // 2) Transformer de glace en vapeur
        SolideTuto.SetActive(false);

        iconeImage.texture = vapeurTexture;

        string text2 = "Maintenant transformez-vous en vapeur pour passer par-dessus cet obstacle !\n" +
            "Levez les bras pour cela !";
        textTuto.text = text2;
        // obstacle
        GazeuxTuto.SetActive(true);
    }

    public void Tutoriel3()
    {
        // 3) Transformer de vapeur en eau
        GazeuxTuto.SetActive(false);

        iconeImage.texture = eauTexture;

        string text3 = "Bravo ! Enfin, revenez en eau liquide pour traverser les grilles.\n" +
            "Faites une vague avec les bras !";
        textTuto.text = text3;
        // obstacle
        LiquideTuto.SetActive(true);
    }

    public void Tutoriel4()
    {
        // 3) Transformer de vapeur en eau
        LiquideTuto.SetActive(false);

        iconeImage.texture = leftTexture;

        string text4 = "Enfin, deplacer vous vers la gauche pour changer de ligne !";
        textTuto.text = text4;
        // obstacle
        MovementTuto.SetActive(true);
    }


    public void SetGoodTiming(bool timing)
    {
        if (!goodTiming)
        {
            goodTiming = timing;
        }
    }

    public void SetInMarquage(bool isSynchro)
    {
        inMarquage = isSynchro;
    }

    public void SetCanCreate(bool create)
    {
        canCreate = create;
    }

    public bool IsInMarquage()
    {
        return inMarquage;
    }

    public void ReussitObstacle()
    {
        if (goodTiming)
        {
            AugmenteScore();
            AugmenteScore();
            textCombo.SetText("+2");
        }
        else
        {
            AugmenteScore();
            textCombo.SetText("");
        }
        AugmenteVitesse();
        goodTiming = false;
        inMarquage = false;
    }

    public void AugmenteVitesse()
    {
        if (speedObstacles < maxSpeedObstacles)
        {
            speedObstacles = minSpeed + nbObstaclesFranchis * 0.05f;
            speedObstacles = Mathf.Min(speedObstacles, maxSpeedObstacles);
        }
    }

    public void AugmenteScore()
    {
        nbObstaclesFranchis++;
        textScore.text = nbObstaclesFranchis.ToString();
    }

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManagerGame>();

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        gameOverMenu.SetActive(false);
        speedObstacles = minSpeed;
        nbObstaclesFranchis = 0;
        goodTiming = false;
        inMarquage = false;
        erreurCol = false;
        highScoreText.text = "Meilleur score : " + PlayerPrefs.GetInt("HighScore", 0).ToString();
        canCreate = true;
        goTuto = 0;
        textTuto.text = "";
        changeStateText.text = "";
        canCreate = true;
        goTuto = 0;
    }

    public int GetNextObstacleType()
    {
        int nextType;

        do
        {
            nextType = Random.Range(0, 3);
        }
        while (nextType == lastObstacleType);

        lastObstacleType = nextType;

        return nextType;
    }

    private GameObject CreateObstacle()
    {
        if (erreurCol)
        {
            inMarquage = false;
            erreurCol = false;
        }
        return Instantiate(MurPrefab);
    }

    private void Update()
    {
        if(goTuto != 0)
        {
            if(goTuto == 1 && currentState == "Ice")
            {
                goTuto = 2;
                Tutoriel2();
            }
            if(goTuto == 2 && currentState == "Steam")
            {
                goTuto = 3;
                Tutoriel3();
            }
            if(goTuto == 3 && currentState == "Water")
            {
                goTuto = 4;
                Tutoriel4();
            }
            if(goTuto == 4 && currentPosition == "Left")
            {
                goTuto = 0;
                MovementTuto.SetActive(false);
                iconeImage.gameObject.SetActive(false);
                moveImage.gameObject.SetActive(true);
                StartGame();
            }
        } else
        {
            if (canCreate)
            {
                CreateObstacle();
                SetSpeedObstacles(speedObstacles);
                canCreate = false;
            }
        }
    }

    private void GameOver()
    {
        Time.timeScale = 0f;
        gameOverMenu.SetActive(true);

        audioManager.PlaySFX(audioManager.game_over);

        int score = nbObstaclesFranchis;

        if (score > PlayerPrefs.GetInt("HighScore", 0))
        {
            scoreText.text = "Score : " + score + " (Nouveau record !)";
            PlayerPrefs.SetInt("HighScore", score);
            highScoreText.text = "Meilleur score : " + score;
        }
        else
        {
            scoreText.text = "Score : " + score;
        }
    }

    public void erreurCollision(Animator animatorObstacle)
    {
        audioManager.PlaySFX(audioManager.wall_hit);

        Animator[] allAnimators = FindObjectsOfType<Animator>();

        SetSpeedObstacles(minSpeed);

        //Supprimer les non n�cessaires
        foreach (Animator animator in allAnimators)
        {
            if (animatorObstacle != animator)
            {
                if (!animator.gameObject.CompareTag("StateText"))
                {
                    animator.speed = 0f;
                    animator.enabled = false;
                    GameObject gameObjectA = animator.gameObject;
                    gameObjectA.SetActive(false);
                    Destroy(gameObjectA);
                }
            }
        }
        animatorObstacle.SetBool("IsTriggered", true);

        erreurCol = true;
        goodTiming = false;
        /*
        combo = 0;
        textCombo.SetText("");
        */
        GameOver();
    }

    public void SetSpeedObstacles(float speed)
    {
        if (speed < minSpeed)
            speed = minSpeed;
        speedObstacles = speed;

        Animator[] allAnimators = FindObjectsOfType<Animator>();

        foreach (Animator animator in allAnimators)
        {
            animator.speed = speedObstacles;
        }
    }

    public float getSpeedObstacles()
    {
        return speedObstacles;
    }
}