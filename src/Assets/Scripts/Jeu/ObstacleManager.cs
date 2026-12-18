using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> obstaclesVoie;
    private string[] obstacleNames = { "Liquide", "Solide", "Gaz" };
    public bool isPassed = false;
    [SerializeField] private float passedLimit;
    [SerializeField] private float destroyLimit;
    [SerializeField] private Animator animator;

    public void SendSignalManager()
    {
        // s'assurer que �a n'envoie le signal qu'une fois
        GameManager.instance.SetCanCreate(true);
    }

    private void Start()
    {
        // Quelle voie aura l'obstacle (0, 1, 2)
        int numVoie = Random.Range(0, 3);
        // Quel obstacle ce sera
        int typeObstacle = GameManager.instance.GetNextObstacleType();

        // Mettre cette voie en obstacle
        GameObject obstacleVoie = obstaclesVoie[numVoie];
        // Obtenir ses enfants
        Transform obstacleChild = obstacleVoie.transform.Find(obstacleNames[typeObstacle]);
        GameObject obstacleObject = obstacleChild.gameObject;
        Transform murChild = obstacleVoie.transform.Find("Mur");
        GameObject murGameObject = murChild.gameObject;

        //Faire dispara�tre Mur et appara�tre obstacle
        murGameObject.SetActive(false);
        obstacleObject.SetActive(true);
    }

    private void Update()
    {
        if (!isPassed && transform.position.z < passedLimit)
        {
            isPassed = true;
            SendSignalManager();
        }

        if (isPassed && transform.position.z < destroyLimit)
        {
            GameManager.instance.ReussitObstacle();
            GameManager.instance.SetInMarquage(false);
            StopAndPreventRestart();
            gameObject.SetActive(false);
            Destroy(gameObject);
        }

        if (!isPassed && !GameManager.instance.IsInMarquage() && isSynchro())
        {
            GameManager.instance.SetInMarquage(true);
        }
    }

    public bool isSynchro()
    {
        bool isSynchro = false;

        //largeur du marquage
        Transform marquageChild = transform.Find("Marquage");
        Collider marquageCollider = marquageChild.GetComponent<Collider>();
        float width = marquageCollider.bounds.size.z;
        if (transform.position.z <= (passedLimit + width))
        {
            isSynchro = true;
        }

        return isSynchro;
    }

    public void StopAnim()
    {
        StopAndPreventRestart();
        gameObject.SetActive(false);
        SendSignalManager();
        Destroy(gameObject);
    }

    // M�thode pour arr�ter l'animation et emp�cher qu'elle ne red�marre
    void StopAndPreventRestart()
    {
        // Si vous utilisez Animator :
        if (animator != null)
        {
            // Arr�tez l'animation
            animator.speed = 0f;
            // D�sactivez le composant Animator pour emp�cher tout red�marrage automatique
            animator.enabled = false;
        }
    }
}