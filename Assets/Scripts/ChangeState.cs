using System;
using UnityEngine;
using TMPro;
using static KinectMovementDetection;
using System.Collections.Generic;

public class ChangeState : MonoBehaviour
{
    [SerializeField] private GameObject _kinectManager;

    private KinectMovementDetection _movementDetection;

    public TextMeshProUGUI changeStateText;

    AudioManagerGame audioManager;

    [SerializeField] private List<GameObject> playerStates;
    private string[] stateNames = { "IceCube", "WaterBall", "GasCloud" };

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManagerGame>();
    }

    public void Start()
    {
        Transform playerWater = playerStates[1].transform;
        GameObject playerObject = playerWater.gameObject;

        _movementDetection = _kinectManager.GetComponent<KinectMovementDetection>();

        playerObject.SetActive(true);
    }

    public void Update()
    {

        if (_movementDetection.currentState == PlayerState.Ice)
        {
            playerStates[0].transform.gameObject.SetActive(true);
            playerStates[1].transform.gameObject.SetActive(false);
            playerStates[2].transform.gameObject.SetActive(false);

        }
        if (_movementDetection.currentState == PlayerState.Water)
        {
            playerStates[0].transform.gameObject.SetActive(false);
            playerStates[1].transform.gameObject.SetActive(true);
            playerStates[2].transform.gameObject.SetActive(false);

        }

        if (_movementDetection.currentState == PlayerState.Steam)
        {
            playerStates[0].transform.gameObject.SetActive(false);
            playerStates[1].transform.gameObject.SetActive(false);
            playerStates[2].transform.gameObject.SetActive(true);

        }

    }

    private void OnTriggerEnter(Collider other)
    {
        GameObject mur = other.gameObject; // le collider est l'obstacle d'une voie (ex : Obstacle voie 1)

        GameObject obstacle = null;

        if (mur.name != "Sol")
        {
            // r�cup�rer l'enfant qui est actif
            for (int i = 0; i < mur.transform.childCount; i++)
            {
                GameObject childTmp = mur.transform.GetChild(i).gameObject;
                if (childTmp.activeSelf)
                {
                    obstacle = childTmp;
                }
            }

            // voir si l'obstacle est un mur
            if (obstacle.name == "Mur")
            {
                GameManager.instance.erreurCollision(mur.GetComponentInParent<Animator>());
            }
            else
            {
                if (obstacle.name == "Solide" && _movementDetection.currentState != PlayerState.Ice)
                {
                    GameManager.instance.erreurCollision(mur.GetComponentInParent<Animator>());
                }
                if (obstacle.name == "Gaz" && _movementDetection.currentState != PlayerState.Steam)
                {
                    GameManager.instance.erreurCollision(mur.GetComponentInParent<Animator>());
                }
                if (obstacle.name == "Liquide" && _movementDetection.currentState != PlayerState.Water)
                {
                    GameManager.instance.erreurCollision(mur.GetComponentInParent<Animator>());
                }
            }
        }
    }
}
