using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float speed = 3f;
    Animator anim;
    Rigidbody2D rb;

    // Jump settings
    public float jumpForce = 7f;
    public LayerMask groundLayer;
    private bool isGrounded;

    public int maxJumps = 2;
    private int jumpsRemaining;

    // Jump particle effect
    public ParticleSystem jumpParticles;

    public int points;
    public int power;
    public int maxPoints = 10;

    public TMP_Text scoreDisplay;

    public Slider powerBar;
    public int maxPower = 5;
    public float powerDuration = 5f;

    private bool powerActive = false;
    private float powerTimer;

    // Sound effects
    public AudioSource moveSound;
    public AudioSource coinSound;
    public AudioSource powerSound;
    public AudioSource enemySound;

    // Background music
    public AudioSource backgroundMusic;

    // Game Over menu
    public GameObject gameOverPanel;
    public TMP_Text gameOverText;
    public bool isPlaying = true;

    private void Start()
    {
        Time.timeScale = 1f;

        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        jumpsRemaining = maxJumps;

        scoreDisplay.text = "Score: " + points;

        powerBar.maxValue = maxPower;
        powerBar.value = power;

        gameOverPanel.SetActive(false);
        isPlaying = true;
    }

    void Update()
    {
        if (!isPlaying)
        {
            return;
        }

        if (Keyboard.current == null)
        {
            return;
        }

        // Check if player has landed
        isGrounded = rb.IsTouchingLayers(groundLayer)
                     && rb.linearVelocity.y <= 0f;

        // Restore jumps when grounded
        if (isGrounded)
        {
            jumpsRemaining = maxJumps;
        }

        // Allow a maximum of two jumps
        if (jumpsRemaining > 0 &&
            (Keyboard.current.spaceKey.wasPressedThisFrame ||
             Keyboard.current.wKey.wasPressedThisFrame ||
             Keyboard.current.upArrowKey.wasPressedThisFrame))
        {
            rb.linearVelocity = new Vector2(0f, jumpForce);

            jumpsRemaining--;
            isGrounded = false;

            moveSound.Play();

            // Emit golden particles when jumping
            jumpParticles.Emit(20);
        }

        // Change animation when airborne
        anim.SetBool("Moving", !isGrounded);

        // Activate power-up
        if (Keyboard.current.qKey.wasPressedThisFrame &&
            power >= maxPower && !powerActive)
        {
            powerActive = true;
            powerTimer = powerDuration;

            power = 0;
            powerBar.value = power;
        }

        if (powerActive)
        {
            powerTimer -= Time.deltaTime;

            if (powerTimer <= 0)
            {
                powerActive = false;
            }
        }

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            QuitGame();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isPlaying)
        {
            return;
        }

        if (collision.CompareTag("Enemy"))
        {
            // Only play enemy sound when not invincible
            if (!powerActive)
            {
                enemySound.Play();
                GameOver(false);
            }
        }

        if (collision.CompareTag("Points"))
        {
            coinSound.Play();

            points++;
            scoreDisplay.text = "Score: " + points;

            if (points >= maxPoints)
            {
                GameOver(true);
            }
        }

        if (collision.CompareTag("Power"))
        {
            powerSound.Play();

            power = Mathf.Min(power + 1, maxPower);
            powerBar.value = power;
        }
    }

    public void GameOver(bool won)
    {
        isPlaying = false;

        if (won)
        {
            gameOverText.text = "You escaped the forest!";
            gameOverText.color = new Color32(242, 209, 127, 255);
        }
        else
        {
            // Stop background music when losing
            if (backgroundMusic != null)
            {
                backgroundMusic.Stop();
            }

            gameOverText.text = "Lost in the forest!";
            gameOverText.color = new Color32(229, 139, 120, 255);
        }

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}