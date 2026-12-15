using UnityEngine;
using Windows.Kinect;

public class KinectManager : MonoBehaviour
{
    private KinectSensor kinectSensor;
    private BodyFrameReader bodyFrameReader;
    private Body[] bodies = null;
    public bool IsBodyDetected { get; private set; }

    void Start()
    {
        // Initialisation de Kinect
        kinectSensor = KinectSensor.GetDefault();

        // Aucune détection par défaut
        IsBodyDetected = false;

        if (kinectSensor != null)
        {
            // D?marrage du capteur
            kinectSensor.Open();

            // Initialisation du lecteur de trame du corps
            bodyFrameReader = kinectSensor.BodyFrameSource.OpenReader();
            if (bodyFrameReader != null)
            {
                bodies = new Body[kinectSensor.BodyFrameSource.BodyCount];
            }
        }
        else
        {
            Debug.LogError("Kinect non détecté.");
        }
    }

    void Update()
    {
        if (bodyFrameReader != null)
        {
            BodyFrame bodyFrame = bodyFrameReader.AcquireLatestFrame();
            if (bodyFrame != null)
            {
                bodyFrame.GetAndRefreshBodyData(bodies);
                
                IsBodyDetected = false;

                foreach (Body body in bodies)
                {
                    if (body != null && body.IsTracked)
                    {
                        IsBodyDetected = true;
                        break;
                    }
                }

                bodyFrame.Dispose();
                bodyFrame = null;
            }
        }
    }

    void OnDestroy()
    {
        // Arr?t du capteur Kinect
        if (kinectSensor != null)
        {
            kinectSensor.Close();
            kinectSensor = null;
        }
    }
}
