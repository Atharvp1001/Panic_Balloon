using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public int currentScore;
    public float timer;

    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;

    public void Update()
    {
        UpdateScore();
    }

    public void UpdateScore()
    {
        if(GameOver.isDead == false)
        {
            timer += Time.deltaTime;

            if (timer >= 1f)
            {
                currentScore += 1;
                timer = 0f;

                scoreText.text = currentScore.ToString("00");
            }
        }
    }

    public void UpdateHighScore()
    {
        if(PlayerPrefs.HasKey("SavedHighScore"))
        {
            if(currentScore > PlayerPrefs.GetInt("SavedHighScore"))
            {
                PlayerPrefs.SetInt("SavedHighScore", currentScore);
            }
        }

        else
        {
            PlayerPrefs.SetInt("SavedHighScore", currentScore);
        }

        finalScoreText.text = currentScore.ToString("00");
        highScoreText.text = PlayerPrefs.GetInt("SavedHighScore").ToString("00");
    }
}
