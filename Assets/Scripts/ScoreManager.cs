using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }
    [SerializeField] private TextMeshProUGUI scoreText;
    public int score = 10;


    private void Awake()
    {
        MakeSingleton();
    }
    private void Start()
    {
        AddScore(0);
    }

    private void Update()
    {
        if(scoreText == null)
        {
            scoreText.text = score.ToString();
        }
    }
    private void MakeSingleton()
    {
        Instance = this;
    }
    public void AddScore(int amount)
    {
        score += amount;
        if(score > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", score);
        }
        scoreText.text = score.ToString();
    }
    public void ResetScore()
    {
        score = 0;
    }
}
