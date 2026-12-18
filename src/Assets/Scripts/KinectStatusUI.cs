using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KinectStatusUI : MonoBehaviour
{
    [SerializeField] private KinectManager kinectManager;

    [SerializeField] private GameObject greenIndicator;
    [SerializeField] private GameObject redIndicator;

    private bool lastState = false;

    private void Start()
    {
        UpdateDisplay(false);
    }

    private void Update()
    {
        bool detected = kinectManager.IsBodyDetected;

        if (detected != lastState)
        {
            UpdateDisplay(detected);
            lastState = detected;
        }
    }

    private void UpdateDisplay(bool detected)
    {
        greenIndicator.SetActive(detected);
        redIndicator.SetActive(!detected);
    }
}
