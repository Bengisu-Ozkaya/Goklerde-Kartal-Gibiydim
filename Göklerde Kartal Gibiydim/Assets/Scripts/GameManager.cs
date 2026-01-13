using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text currentScoreText;

    private int score = 0;

    private void Start()
    {
        score = 0;
        scoreText.text = score.ToString();

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreText.text = "High Score: " + highScore;

        // Oyun baþladýðýnda müziði kontrol et
        CheckMusicState();
    }

    private void CheckMusicState()
    {
        int musicState = PlayerPrefs.GetInt("MusicState", 1);
        if (musicState == 1 && BackgroundMusic.instance != null)
        {
            AudioSource audioSource = BackgroundMusic.instance.GetComponent<AudioSource>();
            if (!audioSource.isPlaying)
            {
                audioSource.UnPause();
            }
        }
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (score > highScore)
        {
            PlayerPrefs.SetInt("HighScore", score);
            highScore = score;
        }

        highScoreText.text = "High Score: " + highScore;
    }

    public void PlayerDied()
    {
        currentScoreText.text = "Your Score: " + score;
    }

    public void RestartGame()
    {
        // Restart öncesi müziði tekrar baþlat
        int musicState = PlayerPrefs.GetInt("MusicState", 1);
        if (musicState == 1 && BackgroundMusic.instance != null)
        {
            BackgroundMusic.instance.GetComponent<AudioSource>().UnPause();
        }

        SceneManager.LoadScene("GameScene");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}