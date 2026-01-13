using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic instance;
    private AudioSource audioSource;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
            audioSource = GetComponent<AudioSource>();

            // Müzik durumunu kontrol et
            int musicState = PlayerPrefs.GetInt("MusicState", 1);
            if (musicState == 1)
            {
                audioSource.Play();
            }
        }
    }

    // Sahne deðiþtiðinde müzik durumunu kontrol et
    private void OnEnable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnityEngine.SceneManagement.SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, UnityEngine.SceneManagement.LoadSceneMode mode)
    {
        // Ana menüye dönüldüðünde müzik durumunu kontrol et
        if (scene.name == "MainMenu")
        {
            int musicState = PlayerPrefs.GetInt("MusicState", 1);
            if (musicState == 1 && !audioSource.isPlaying)
            {
                audioSource.UnPause();
            }
        }
    }
}