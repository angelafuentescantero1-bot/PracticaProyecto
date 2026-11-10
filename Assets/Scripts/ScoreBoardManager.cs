using UnityEngine;
using TMPro;
public class ScoreBoardManager : MonoBehaviour
{
    //private int score;
    [SerializeField] TMP_Text scoreBoardText;
    int save_score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreBoardText.text = GameSceneManager.Instance.score.ToString();
    }
    public void IncreaseScore(int amount)
    {
        GameSceneManager.Instance.score += amount;
        scoreBoardText.text = GameSceneManager.Instance.score.ToString();
    }
    public void SaveScore()
    {
        save_score = GameSceneManager.Instance.score;
        GameSceneManager.Instance.score = save_score;
    }

    public void RestartScore()
    {
        GameSceneManager.Instance.score = save_score;
        scoreBoardText.text = GameSceneManager.Instance.score.ToString();
    }

}
