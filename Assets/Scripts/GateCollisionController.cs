using UnityEngine;

public class GateCollisionController : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerCollisionManager playerCollisionManager = FindAnyObjectByType<PlayerCollisionManager>();
            if (playerCollisionManager)
            {
                playerCollisionManager.LoadNextLevel();
                ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
                if (scoreBoardManager)
                {
                    scoreBoardManager.SaveScore();
                    
                }
            }
        }
    }
}
