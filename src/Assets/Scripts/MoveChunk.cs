using UnityEngine;

public class MoveChunk : MonoBehaviour
{

    private void Update()
    {
        if(GameManager.instance.goTuto == 0)
        {
            transform.position += new Vector3(0, 0, -0.1f) * GameManager.instance.getSpeedObstacles();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("PGDestroyWall"))
        {
            Destroy(gameObject);
        }
    }
}
