using UnityEngine;

public class GameSceneManager : MonoBehaviour
{
    
    public static GameSceneManager Instance;

    public int score;
    public int save_score = 0;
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
