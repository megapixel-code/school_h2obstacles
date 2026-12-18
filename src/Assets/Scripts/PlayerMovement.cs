using UnityEngine;
using UnityEngine.UIElements;

public enum Voie
{
    Gauche,
    Milieu,
    Droite
}

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private GameObject _kinectManager;

    private KinectMovementDetection _movementDetection;

    private Vector3 leftLane;
    private Vector3 midleLane;
    private Vector3 rightLane;
    private Vector3 currentPosition;

    private Voie _currentLane = Voie.Milieu;
    private Voie _targetLane = Voie.Milieu;

    private bool isChangingLane = false;

    public float speed = 5.0f;

    public void Start()
    {
        currentPosition = transform.position;
        leftLane = new Vector3(-10f, currentPosition.y, currentPosition.z);
        midleLane = new Vector3(0f, currentPosition.y, currentPosition.z);
        rightLane = new Vector3(10f, currentPosition.y, currentPosition.z);
        _movementDetection = _kinectManager.GetComponent<KinectMovementDetection>();
    }

    Vector3 SwitchLane()
    {
        switch (_targetLane)
        {
            case Voie.Gauche:
                return leftLane;
            case Voie.Droite:
                return rightLane;
            default:
                return midleLane;
        }
    }

    void Update()
    {
        if (!isChangingLane && _currentLane == _targetLane)
        {
            if (_movementDetection.movement == "Left")
                _targetLane = Voie.Gauche;
            if (_movementDetection.movement == "Middle")
                _targetLane = Voie.Milieu;
            if (_movementDetection.movement == "Right")
                _targetLane = Voie.Droite;

            isChangingLane = true;
        }

        Vector3 newLane = Vector3.Lerp(transform.position, SwitchLane(), speed * Time.deltaTime);
        transform.position = newLane;

        float positionDifference = Vector3.Distance(transform.position, newLane);
        if (positionDifference < 0.1f)
        {
            isChangingLane = false;
            _currentLane = _targetLane;
            _movementDetection.movement = "";
        }
    }
}