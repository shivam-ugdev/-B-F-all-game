using UnityEngine;
using UnityEngine.UI;
public class Score : MonoBehaviour
{
    public int score;
    int highScore;

    int nextSpeedScore = 20;
    public Text scoreText;
    public Text highScoreText;

    void Start()
    {
        score = 0;
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateUI();
    }
    private void Update()
    {
        if (score >= nextSpeedScore)
        {
            GameSpeed.platformSpeed += 0.6f;
            GameSpeed.platformSpeed = Mathf.Min(GameSpeed.platformSpeed, GameSpeed.maxSpeed);
            nextSpeedScore += 20;

        }
/*        scoreText.text = "Score: " + score;
*/    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Platform")
        {
            score++;
            if (score > highScore)
            {
                highScore = score;
                PlayerPrefs.SetInt("HighScore", highScore);
            }

            UpdateUI();
        }
    }
    void UpdateUI()
    {
        scoreText.text = "Score : " + score;
        highScoreText.text = "High Score : " + highScore;
    }
}
