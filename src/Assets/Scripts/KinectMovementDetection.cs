using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using TMPro;
using UnityEngine;
using Windows.Kinect;

public class KinectMovementDetection : MonoBehaviour
{
    private KinectSensor _sensor;
    private BodyFrameReader _reader;
    public Body[] _bodies = null;

    // Gestures detection thresholds
    private const float WaveGestureThreshold = 1.0f;

    // Player states
    private GameObject _player;
    public enum PlayerState { Water, Ice, Steam };
    private PlayerState _currentState = PlayerState.Water;
    PlayerState oldState = PlayerState.Water;
    public PlayerState currentState
    {
        get { return _currentState; }
        set { _currentState = value; }
    }

    private ulong trackingID = 0;

    private ChangeState _changeState;

    // Lane thresholds
    private const float LeftLaneThreshold = -0.15f;
    private const float RightLaneThreshold = 0.15f;
    private string _movement;
    public string movement { get { return _movement; } set { _movement = value; } }

    // Previous joint positions
    private Vector3 _previousLeftHandPosition;
    private Vector3 _previousRightHandPosition;
    private Vector3 _previousSpineBasePosition;

    public float handSpeed = 1;

    public TextMeshProUGUI changeStateText;
    private Animator _changeStateAnimator;

    AudioManagerGame audioManager;

    private void Awake()
    {
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManagerGame>();

        _changeStateAnimator = changeStateText.GetComponent<Animator>();

        _player = GameObject.FindGameObjectWithTag("Player");
    }

    // Start is called before the first frame update
    void Start()
    {
        _sensor = KinectSensor.GetDefault();

        if (_sensor != null)
        {
            _reader = _sensor.BodyFrameSource.OpenReader();

            if (!_sensor.IsOpen)
            {
                _sensor.Open();
            }
        }
    }

    public bool IsBodyDetected(Body body)
    {
        if (body != null && body.IsTracked)
            return true;

        return false;
    }

    // Update is called once per frame
    void Update()
    {
        if (_reader != null)
        {
            var frame = _reader.AcquireLatestFrame();
            if (frame != null)
            {
                if (_bodies == null)
                {
                    _bodies = new Body[_sensor.BodyFrameSource.BodyCount];
                }

                frame.GetAndRefreshBodyData(_bodies);
                Body firstTrackedBody = null;
                foreach (var body in _bodies)
                {
                    if (trackingID == 0 && body.TrackingId != 0)
                    {
                        trackingID = body.TrackingId;
                    }
                    Debug.Log($"trackingId: {trackingID} | Body ID: {body.TrackingId} | IsTracked: {IsBodyDetected(body)}");
                    if (trackingID != 0 && body != null && body.TrackingId == trackingID)
                    {
                        Debug.Log($"Im in !!!!!");
                        firstTrackedBody = body;
                    }
                }

                if (!IsBodyDetected(firstTrackedBody))
                {
                    trackingID = 0;
                }
                else 
                { 
                    DetectMovement(firstTrackedBody);
                    DetectGestures(firstTrackedBody);
                }

                frame.Dispose();
                frame = null;
            }
        }
    }

    // Detect horizontal movement and display messages
    private void DetectMovement(Body body)
    {
        var joints = body.Joints;

        if (joints[JointType.SpineMid].Position.X < LeftLaneThreshold)
        {
            // Debug.Log("Player moved to the left lane.");
            _movement = "Left";
            GameManager.instance.currentPosition = _movement;
        }
        else if (joints[JointType.SpineMid].Position.X > RightLaneThreshold)
        {
            // Debug.Log("Player moved to the right lane.");
            _movement = "Right";
            GameManager.instance.currentPosition = _movement;
        }
        else if (joints[JointType.SpineMid].Position.X > LeftLaneThreshold && joints[JointType.SpineMid].Position.X < RightLaneThreshold)
        {
            // Debug.Log("Player moved to the middle lane.");
            _movement = "Middle";
            GameManager.instance.currentPosition = _movement;
        }
    }

    // Detect gestures based on body joint positions
    private void DetectGestures(Body body)
    {
        //ChangePlayerState(PlayerState.Water);

        var joints = body.Joints;
        bool goodTiming = false;

        Vector3 leftHandPosition = new Vector3(joints[JointType.HandLeft].Position.X, joints[JointType.HandLeft].Position.Y, joints[JointType.HandLeft].Position.Z);
        Vector3 rightHandPosition = new Vector3(joints[JointType.HandRight].Position.X, joints[JointType.HandRight].Position.Y, joints[JointType.HandRight].Position.Z);

        /// Calculate vertical distance between current and previous hand positions
        float leftHandVerticalDelta = leftHandPosition.y - _previousLeftHandPosition.y;
        float rightHandVerticalDelta = rightHandPosition.y - _previousRightHandPosition.y;

        // Calculate horizontal distance between current and previous hand positions
        float leftHandHorizontalDelta = leftHandPosition.x - _previousLeftHandPosition.x;
        float rightHandHorizontalDelta = rightHandPosition.x - _previousRightHandPosition.x;

        // Thresholds for vertical and horizontal movement
        float verticalThreshold = 0.05f;
        float horizontalThreshold = 0.05f;

        // Minimum distance from the body to consider as a wave gesture
        float minDistanceFromBody = 0.1f;

        // Detect wave gesture - water
        if ((leftHandVerticalDelta < -verticalThreshold && rightHandVerticalDelta > verticalThreshold) ||
            (leftHandVerticalDelta > verticalThreshold && rightHandVerticalDelta < -verticalThreshold))
        {
            if (_currentState == PlayerState.Water)
            {
                return;
            }

            // Ensure horizontal movement is minimal to filter out accidental gestures
            if (Mathf.Abs(leftHandHorizontalDelta) < horizontalThreshold && Mathf.Abs(rightHandHorizontalDelta) < horizontalThreshold)
            {
                // Additional check: ensure the hands are not too close to the body
                if ((leftHandPosition.z > joints[JointType.SpineShoulder].Position.Z + minDistanceFromBody &&
                    rightHandPosition.z > joints[JointType.SpineShoulder].Position.Z + minDistanceFromBody) ||
                    (leftHandPosition.z < joints[JointType.SpineShoulder].Position.Z + minDistanceFromBody &&
                    rightHandPosition.z < joints[JointType.SpineShoulder].Position.Z + minDistanceFromBody))
                {
                    goodTiming = true;

                    if (oldState == PlayerState.Ice)
                    {
                        UpdateChangeStateText("FUSION");

                        Vector3 particuleSpawnPoint = _player.transform.position + new Vector3(0f, 1.5f, 0f);

                        ParticuleManager.Instance.PlayParticle(ParticuleManager.StateTransition.IceToWater, particuleSpawnPoint);

                        audioManager.PlaySFX(audioManager.fusion);
                        audioManager.PlaySFX(audioManager.water_transformation);
                    }

                    if (oldState == PlayerState.Steam)
                    {
                        UpdateChangeStateText("LIQUEFACTION");

                        Vector3 particuleSpawnPoint = _player.transform.position + new Vector3(0f, 8.0f, 0f);

                        ParticuleManager.Instance.PlayParticle(ParticuleManager.StateTransition.SteamToWater, particuleSpawnPoint);

                        audioManager.PlaySFX(audioManager.condensation);
                        audioManager.PlaySFX(audioManager.water_transformation);
                    }
                }

                ChangePlayerState(PlayerState.Water);
            }
        }

        // Detect crouch - ice
        else if ((joints[JointType.HandRight].Position.X < joints[JointType.SpineMid].Position.X &&
            joints[JointType.HandLeft].Position.X > joints[JointType.SpineMid].Position.X) &&
            (joints[JointType.HandRight].Position.Y < joints[JointType.Head].Position.Y &&
            joints[JointType.HandLeft].Position.Y < joints[JointType.Head].Position.Y) ||
            (joints[JointType.HandRight].Position.X < joints[JointType.HandLeft].Position.X + horizontalThreshold &&
            joints[JointType.HandRight].Position.X > joints[JointType.HandLeft].Position.X - horizontalThreshold &&
            joints[JointType.HandRight].Position.Y < joints[JointType.HandLeft].Position.Y + verticalThreshold &&
            joints[JointType.HandRight].Position.Y > joints[JointType.HandLeft].Position.Y - verticalThreshold))
        {
            if (_currentState == PlayerState.Ice)
            {
                return;
            }

            // If the arms were not crossed before:
            //if (_previousRightHandPosition.x > joints[JointType.SpineMid].Position.X || _previousLeftHandPosition.x < joints[JointType.SpineMid].Position.X)
            if (!((_previousRightHandPosition.x < joints[JointType.SpineMid].Position.X &&
            _previousLeftHandPosition.x > joints[JointType.SpineMid].Position.X) &&
            (_previousRightHandPosition.y < joints[JointType.Head].Position.Y &&
            _previousLeftHandPosition.y < joints[JointType.Head].Position.Y) ||
            (_previousRightHandPosition.x < _previousLeftHandPosition.x + horizontalThreshold &&
            _previousRightHandPosition.x > _previousLeftHandPosition.x - horizontalThreshold &&
            _previousRightHandPosition.y < _previousLeftHandPosition.y + verticalThreshold &&
            _previousRightHandPosition.y > _previousLeftHandPosition.y - verticalThreshold)))
            {
                goodTiming = true;

                if (oldState == PlayerState.Water)
                {
                    UpdateChangeStateText("SOLIDIFICATION");

                    Vector3 particuleSpawnPoint = _player.transform.position + new Vector3(0f, 1.5f, 0f);

                    ParticuleManager.Instance.PlayParticle(ParticuleManager.StateTransition.WaterToIce, particuleSpawnPoint);

                    audioManager.PlaySFX(audioManager.solidification);
                    audioManager.PlaySFX(audioManager.ice_transformation);
                }

                if (oldState == PlayerState.Steam)
                {
                    UpdateChangeStateText("CONDENSATION");

                    Vector3 particuleSpawnPoint = _player.transform.position + new Vector3(0f, 10.0f, 0f);

                    ParticuleManager.Instance.PlayParticle(ParticuleManager.StateTransition.SteamToIce, particuleSpawnPoint);

                    audioManager.PlaySFX(audioManager.condensation_solide);
                    audioManager.PlaySFX(audioManager.ice_transformation);
                }
            }

            ChangePlayerState(PlayerState.Ice);
        }

        // Detect raise arms gesture - steam
        else if (joints[JointType.HandRight].Position.Y > joints[JointType.Head].Position.Y &&
            joints[JointType.HandLeft].Position.Y > joints[JointType.Head].Position.Y)
        {
            if (_currentState == PlayerState.Steam)
            {
                return;
            }

            // If the arms were below head before:
            if (_previousLeftHandPosition.y < joints[JointType.Head].Position.Y || _previousRightHandPosition.y < joints[JointType.Head].Position.Y)
            {
                goodTiming = true;

                if (oldState == PlayerState.Ice)
                {
                    UpdateChangeStateText("SUBLIMATION");

                    Vector3 particuleSpawnPoint = _player.transform.position + new Vector3(0f, 1.5f, 0f);

                    ParticuleManager.Instance.PlayParticle(ParticuleManager.StateTransition.IceToSteam, particuleSpawnPoint);

                    audioManager.PlaySFX(audioManager.sublimation);
                    audioManager.PlaySFX(audioManager.steam_transformation);
                }

                if (oldState == PlayerState.Water)
                {
                    UpdateChangeStateText("VAPORISATION");

                    Vector3 particuleSpawnPoint = _player.transform.position + new Vector3(0f, 1.5f, 0f);

                    ParticuleManager.Instance.PlayParticle(ParticuleManager.StateTransition.WaterToSteam, particuleSpawnPoint);

                    audioManager.PlaySFX(audioManager.evaporation);
                    audioManager.PlaySFX(audioManager.steam_transformation);
                }
            }

            ChangePlayerState(PlayerState.Steam);
        }

        if (!GameManager.instance.IsInMarquage())
        {
            goodTiming = false;
        }

        GameManager.instance.SetGoodTiming(goodTiming);

        // Store current positions as previous positions for the next frame
        _previousLeftHandPosition = leftHandPosition;
        _previousRightHandPosition = rightHandPosition;
    }

    IEnumerator WaitForSeconds(int seconds)
    {
        yield return new WaitForSecondsRealtime(seconds);
    }

    // Change player state based on detected gesture
    private void ChangePlayerState(PlayerState newState)
    {
        if (_currentState != newState)
        {
            oldState = _currentState;
            _currentState = newState;
            GameManager.instance.currentState = newState.ToString();
        }
    }

    // Update the state text and play the pulse animation
    private void UpdateChangeStateText(string newStateString)
    {
        changeStateText.text = newStateString;

        if (_changeStateAnimator != null)
        {
            _changeStateAnimator.SetTrigger("Pulse");
        }
    }

    // Clean up Kinect resources
    private void OnDestroy()
    {
        if (_reader != null)
        {
            _reader.Dispose();
            _reader = null;
        }

        if (_sensor != null)
        {
            if (_sensor.IsOpen)
            {
                _sensor.Close();
            }

            _sensor = null;
        }
    }
}