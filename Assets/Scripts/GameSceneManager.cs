using UnityEngine;

public class GameSceneManager : MonoBehaviour
{
    
    public static GameSceneManager Instance;

    public int score;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            score = 0;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
