using UnityEngine;

public class ProceduralGeneration : MonoBehaviour
{
    [SerializeField] private GameObject chunk;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PGSpawnWall"))
            Instantiate(chunk, new Vector3(0, 0, 416f), Quaternion.identity);
    }
}
