using UnityEngine;
using TMPro;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rigidBody2D;

    [SerializeField] private float jumpSpeed = 3f;
    [SerializeField] private GameObject deathScreen;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private AudioSource dieSFX;
    [SerializeField] private AudioSource wingSFX;
    [SerializeField] private AudioSource scoreSFX;

    void Start()
    {
        deathScreen.SetActive(false);
        Time.timeScale = 1f;
        rigidBody2D = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rigidBody2D.linearVelocity = new Vector2(rigidBody2D.linearVelocity.x, jumpSpeed);
            wingSFX.Play();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Scoring"))
        {
            FindObjectOfType<GameManager>().IncreaseScore();
            scoreSFX.Play();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Time.timeScale = 0;
            deathScreen.SetActive(true);
            scoreText.text = " ";

            dieSFX.Play();

            // Ölüm durumu 
            GameManager gameManager = FindObjectOfType<GameManager>();
            if (gameManager != null)
            {
                gameManager.PlayerDied();
            }

            // Müziği durdur
            PauseBackgroundMusic pauseMusic = FindObjectOfType<PauseBackgroundMusic>();
            if (pauseMusic != null)
            {
                pauseMusic.PauseMusicDeath();
            }
        }
    }
}