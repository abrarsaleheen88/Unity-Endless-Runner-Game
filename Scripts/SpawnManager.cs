using UnityEngine;

public class SpawnManager : MonoBehaviour
{   

    public GameObject SpawnPrefab;
    private Vector3 SpawnPos = new Vector3(15, 0, 0);
    private float startDelay = 2;
    private float repeatRate = 2;
    private PlayerController playerController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating ("SpawnObstacle",startDelay,repeatRate) ;
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
      
    }

    // Update is called once per frame
    void SpawnObstacle()

    {   if (playerController.gameOver == false)
        {
            Instantiate(SpawnPrefab, SpawnPos, SpawnPrefab.transform.rotation);
        }
    }
}
