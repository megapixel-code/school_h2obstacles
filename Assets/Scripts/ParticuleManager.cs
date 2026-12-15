using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticuleManager : MonoBehaviour
{
    public static ParticuleManager Instance;

    [SerializeField] private GameObject iceToWaterPrefab;
    [SerializeField] private GameObject iceToSteamPrefab;
    [SerializeField] private GameObject steamToWaterPrefab;
    [SerializeField] private GameObject steamToIcePrefab;
    [SerializeField] private GameObject waterToIcePrefab;
    [SerializeField] private GameObject waterToSteamPrefab;

    public enum StateTransition
    {
        IceToWater,
        IceToSteam,
        SteamToWater,
        SteamToIce,
        WaterToIce,
        WaterToSteam
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Play a particle effect based on the state transition at the given position
    public void PlayParticle(StateTransition transition, Vector3 position)
    {
        GameObject prefab = null;

        switch (transition)
        {
            case StateTransition.IceToWater:
                prefab = iceToWaterPrefab;
                break;
            case StateTransition.IceToSteam:
                prefab = iceToSteamPrefab;
                break;
            case StateTransition.SteamToWater:
                prefab = steamToWaterPrefab;
                break;
            case StateTransition.SteamToIce:
                prefab = steamToIcePrefab;
                break;
            case StateTransition.WaterToIce:
                prefab = waterToIcePrefab;
                break;
            case StateTransition.WaterToSteam:
                prefab = waterToSteamPrefab;
                break;
        }

        if (prefab != null)
        {
            Instantiate(prefab, position, prefab.transform.rotation);
        }
    }
}
