using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Estadísticas del Juego")]
    public int score = 0;
    public int targetScore = 250; // Puntos necesarios para ganar
    public int lives = 3;

    [Header("Control de Frutas Perdidas")]
    public int missedFruits = 0;
    public int maxMissedFruits = 10;

    [Header("Referencias de UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI missedText;
    public GameObject gameOverPanel;
    public GameObject winnerPanel; // Panel de Victoria

    [Header("Estado del Juego")]
    public bool isGameOver = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winnerPanel != null) winnerPanel.SetActive(false);

        UpdateUI();
    }

    public void AddScore(int amount)
    {
        if (isGameOver) return;

        score += amount;
        UpdateUI();

        // Verificar si se alcanzó la meta para ganar
        if (score >= targetScore)
        {
            WinGame();
        }
    }

    public void LoseLife(int amount)
    {
        if (isGameOver) return;

        lives -= amount;
        if (lives <= 0)
        {
            lives = 0;
            GameOver();
        }

        UpdateUI();
    }

    public void MissFruit()
    {
        if (isGameOver) return;

        missedFruits++;
        if (missedFruits >= maxMissedFruits)
        {
            GameOver();
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Puntos: " + score;
        if (livesText != null) livesText.text = "Vidas: " + lives;
        if (missedText != null) missedText.text = "Frutas rotas: " + missedFruits + "/" + maxMissedFruits;
    }

    void GameOver()
    {
        isGameOver = true;
        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        Debug.Log("🚨 ¡GAME OVER!");
    }

    void WinGame()
    {
        isGameOver = true;
        Time.timeScale = 0f; // Congela el juego al ganar

        if (winnerPanel != null)
        {
            winnerPanel.SetActive(true);
        }

        Debug.Log("🏆 ¡HAS GANADO!");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}