using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject scorePanel;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private GameObject soundOffbutton;
    [SerializeField] private GameObject soundOnbutton;
    [SerializeField] private GameObject quitButton;

    private bool isScorePanelActive = false;
    private int musicState;

    private void Start()
    {
        Time.timeScale = 1f;
        scorePanel.SetActive(false);

        musicState = PlayerPrefs.GetInt("MusicState", 1);
        UpdateSoundButtons();
    }

    private void UpdateSoundButtons()
    {
        if (musicState == 1) // Ses açýk
        {
            soundOnbutton.SetActive(true);
            soundOffbutton.SetActive(false);

            if (BackgroundMusic.instance != null)
            {
                BackgroundMusic.instance.GetComponent<AudioSource>().UnPause();
            }
        }
        else // Ses kapalý
        {
            soundOnbutton.SetActive(false);
            soundOffbutton.SetActive(true);

            if (BackgroundMusic.instance != null)
            {
                BackgroundMusic.instance.GetComponent<AudioSource>().Pause();
            }
        }
    }

    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void Scoreboard()
    {
        isScorePanelActive = !isScorePanelActive;
        scorePanel.SetActive(isScorePanelActive);

        if (isScorePanelActive)
        {
            bestScoreText.text = "Best Score: " + PlayerPrefs.GetInt("HighScore", 0);
        }
    }

    public void SoundToggle()
    {
        if (soundOnbutton.activeSelf) // Ses açýksa sesi kapat
        {
            musicState = 0;
            PlayerPrefs.SetInt("MusicState", 0);

            if (BackgroundMusic.instance != null)
            {
                BackgroundMusic.instance.GetComponent<AudioSource>().Pause();
            }
        }
        else // Ses kapalýysa sesi aç
        {
            musicState = 1;
            PlayerPrefs.SetInt("MusicState", 1);

            if (BackgroundMusic.instance != null)
            {
                BackgroundMusic.instance.GetComponent<AudioSource>().UnPause();
            }
        }

        PlayerPrefs.Save();
        UpdateSoundButtons();
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}