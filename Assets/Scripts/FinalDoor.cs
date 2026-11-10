using UnityEngine;

public class FinalDoor : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    PlayerCollisionManager playerCollisionManager;
    void Start()
    {
        playerCollisionManager = FindAnyObjectByType<PlayerCollisionManager>();
        playerCollisionManager.winText.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            if (playerCollisionManager)
            {
                playerCollisionManager.Win(); 
            }
        }
    }
}

