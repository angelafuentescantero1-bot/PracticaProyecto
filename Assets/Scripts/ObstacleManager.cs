
using UnityEngine;

public class ObstacleManager : MonoBehaviour
{
    public GameObject[] obstacles; // Array de obstáculos que se activarán secuencialmente

    public float initialDelay = 1f;
    public float extraDelay = 0.5f;

    private int currentObstacle = 0;

    void Start()
    {
        // Desactivamos todos los obstáculos
        for (int i = 0; i < obstacles.Length; i++)
        {
            obstacles[i].SetActive(false);
        }

        // Activamos el primer obstáculo
        obstacles[0].SetActive(true);
    }

    public void ActivateNext()
    {
        currentObstacle++;

        if (currentObstacle < obstacles.Length)
        {
            obstacles[currentObstacle].SetActive(true);

            initialDelay += extraDelay;
        }
    }
}
