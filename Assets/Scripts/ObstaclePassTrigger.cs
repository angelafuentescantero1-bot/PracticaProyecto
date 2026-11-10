using UnityEngine;

public class ObstaclePassTrigger : MonoBehaviour
{
    PlayerCollisionManager playerCollisionManager;
    void Start()
    {
        playerCollisionManager = FindAnyObjectByType<PlayerCollisionManager>();
        playerCollisionManager.gameoverText.SetActive(false);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {

            GetComponent<Collider>().enabled = false;
            
        }
        
    }
}
