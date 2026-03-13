using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    [SerializeField] TextMeshProUGUI scoreText;

    int score = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        scoreText.text = "Score: " + score;
    }

    void Awake()
    {
        Instance = this;
    }

    // Update is called once per frame
    public void AddScore()
    {
        score++;
        if (score > 10)
        {
            scoreText.text = "YOU WIN";
        }
        else
        {
            scoreText.text = "Score: " + score;
        }
    }
}
