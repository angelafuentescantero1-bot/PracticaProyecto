
using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerCollisionManager : MonoBehaviour
{
    
    public GameObject winText;
    public GameObject gameoverText;
    public float tiempo;       
   
    void Update()
    {
        if (gameoverText.activeSelf && Time.unscaledTime - tiempo >= 1f)
        {
            Time.timeScale = 1f;
            RestartScore();
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Obstacle")||other.gameObject.CompareTag("Ground") ||
            other.gameObject.CompareTag("Ceiling"))
        {

            GameOver();
        }
    }
    public void RestartScore()
    {
        ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
        if (scoreBoardManager)
        {
            scoreBoardManager.RestartScore();
        }
    }

    public void LoadNextLevel()
    {
        int CurrentScene = SceneManager.GetActiveScene().buildIndex;
        
        if (CurrentScene == 0)
        {
            ScoreBoardManager scoreBoardManager = FindAnyObjectByType<ScoreBoardManager>();
            if (scoreBoardManager)
            {
                scoreBoardManager.SaveScore();
            }
        }
        SceneManager.LoadScene((CurrentScene + 1) % SceneManager.sceneCountInBuildSettings);
    }
    public void GameOver()
    {
        gameoverText.SetActive(true);
        tiempo = Time.unscaledTime;
    }
    public void Win()
    {
        winText.SetActive(true);
        Time.timeScale = 0f;
    }
}
