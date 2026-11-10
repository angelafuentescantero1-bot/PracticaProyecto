
using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed = 2f;
    public float distance = 2f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float movement = Mathf.Sin(Time.time * speed) * distance; // sinusoidal movement
                    //Time.time is used to create a smooth oscillating movement over time
        transform.position = new Vector3(
            startPosition.x,
            startPosition.y + movement,
            startPosition.z
        );
    }
}
