using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Serializable]
    public class LevelConfig
    {
        public string levelName = "¡El accidente!";
        [TextArea(1, 2)]
        public string objectiveDescription = "";
        public int targetScore = 250;
        public int maxMissedFruits = 10;
        public float spawnInterval = 1.2f;
        public float fallingSpeedMultiplier = 1f;
        public float levelDuration = 0f; // > 0 si quieres nivel por tiempo (ej. Nivel 5)
    }

    [Header("Configuración de los 5 Niveles")]
    public int currentLevelIndex = 0;
    public LevelConfig[] levels = new LevelConfig[]
    {
        new LevelConfig
        {
            levelName = "¡El accidente!",
            objectiveDescription = "Atrapa frutas y verduras para comenzar a salvar los ingredientes.",
            targetScore = 150,
            maxMissedFruits = 10,
            spawnInterval = 1.35f,
            fallingSpeedMultiplier = 0.85f,
            levelDuration = 0f
        },
        new LevelConfig
        {
            levelName = "¡Más comida!",
            objectiveDescription = "Atrapa más frutas y verduras antes de que lleguen al suelo.",
            targetScore = 220,
            maxMissedFruits = 10,
            spawnInterval = 1.15f,
            fallingSpeedMultiplier = 1.05f,
            levelDuration = 0f
        },
        new LevelConfig
        {
            levelName = "¡Cuidado con las herramientas!",
            objectiveDescription = "Salva los ingredientes mientras esquivas las herramientas del almacén.",
            targetScore = 300,
            maxMissedFruits = 10,
            spawnInterval = 1.0f,
            fallingSpeedMultiplier = 1.2f,
            levelDuration = 0f
        },
        new LevelConfig
        {
            levelName = "¡Cocina en peligro!",
            objectiveDescription = "Consigue suficientes ingredientes evitando numerosos obstáculos.",
            targetScore = 400,
            maxMissedFruits = 10,
            spawnInterval = 0.85f,
            fallingSpeedMultiplier = 1.15f,
            levelDuration = 0f
        },
        new LevelConfig
        {
            levelName = "¡Salvemos el restaurante!",
            objectiveDescription = "Atrapa ingredientes y sobrevive hasta alcanzar los 500 puntos.",
            targetScore = 500,
            maxMissedFruits = 10,
            spawnInterval = 0.75f,
            fallingSpeedMultiplier = 1.15f,
            levelDuration = 0f
        }
    };

    [Header("Estadísticas del Juego")]
    public int score = 0;
    public int targetScore = 250;
    public int lives = 3;
    public int initialLives = 3;

    [Header("Control de Frutas Perdidas")]
    public int missedFruits = 0;
    public int maxMissedFruits = 10;

    [Header("Intro de Nivel y Contador (3 - 2 - 1 - ¡A jugar!)")]
    public GameObject levelIntroPanel;
    public TextMeshProUGUI levelTitleText;
    public TextMeshProUGUI countdownText;
    public float stepDuration = 0.85f;
    public string goText = "¡A jugar!";

    [Header("Referencias de UI")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI livesText;
    public TextMeshProUGUI missedText;
    public GameObject gameOverPanel;
    public GameObject winnerPanel;
    public Image winnerBackgroundImage;
    public Sprite victoryWithNextSprite;
    public Sprite victoryFinalSprite;
    public GameObject nextLevelButtonObject;

    [Header("Objetos de Gameplay")]
    public GameObject chefObject;
    public GameObject spawnerObject;

    [Header("Navegación de Escenas")]
    public string mainMenuSceneName = "menu_fernando";
    public bool returnToMenuAfterFinalLevel = false;

    [Header("Estado del Juego")]
    public bool isGameOver = false;
    public bool isLevelStarting = false;

    private Coroutine introRoutine;
    private float levelTimer = 0f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        if (PlayerPrefs.HasKey("SelectedLevelIndex"))
        {
            int chosenLevel = PlayerPrefs.GetInt("SelectedLevelIndex", 0);
            if (levels != null && levels.Length > 0)
            {
                currentLevelIndex = Mathf.Clamp(chosenLevel, 0, levels.Length - 1);
            }
            else
            {
                currentLevelIndex = Mathf.Max(0, chosenLevel);
            }
            PlayerPrefs.DeleteKey("SelectedLevelIndex");
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        lives = initialLives;
        StartLevel(currentLevelIndex);
    }

    private void Update()
    {
        if (isGameOver || isLevelStarting) return;

        LevelConfig cfg = GetCurrentLevelConfig();
        if (cfg != null && cfg.levelDuration > 0f)
        {
            levelTimer -= Time.deltaTime;
            if (levelTimer <= 0f)
            {
                levelTimer = 0f;
                WinGame();
            }
        }
    }

    public LevelConfig GetCurrentLevelConfig()
    {
        if (levels == null || levels.Length == 0) return null;
        int clamped = Mathf.Clamp(currentLevelIndex, 0, levels.Length - 1);
        return levels[clamped];
    }

    public void StartLevel(int levelIdx)
    {
        if (introRoutine != null)
        {
            StopCoroutine(introRoutine);
        }

        Time.timeScale = 1f;
        isGameOver = false;
        isLevelStarting = true;

        if (levels != null && levels.Length > 0)
        {
            currentLevelIndex = Mathf.Clamp(levelIdx, 0, levels.Length - 1);
            LevelConfig cfg = levels[currentLevelIndex];
            targetScore = cfg.targetScore;
            maxMissedFruits = 10;
            levelTimer = cfg.levelDuration;
        }
        else
        {
            maxMissedFruits = 10;
        }

        score = 0;
        missedFruits = 0;
        lives = initialLives;

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winnerPanel != null) winnerPanel.SetActive(false);

        ClearActiveFallingObjects();
        SetGameplayHUDActive(true);
        SetChefVisibleAndEnabled(true);

        if (spawnerObject != null)
        {
            spawnerObject.SetActive(false);
        }

        UpdateUI();
        introRoutine = StartCoroutine(LevelIntroSequence());
    }

    private IEnumerator LevelIntroSequence()
    {
        string displayTitle = GetCurrentLevelConfig() != null
            ? GetCurrentLevelConfig().levelName
            : ("Nivel " + (currentLevelIndex + 1));

        if (levelIntroPanel != null) levelIntroPanel.SetActive(true);
        if (levelTitleText != null) levelTitleText.text = displayTitle;

        string[] steps = { "3", "2", "1", goText };
        foreach (string step in steps)
        {
            if (countdownText != null) countdownText.text = step;
            yield return new WaitForSecondsRealtime(stepDuration);
        }

        if (levelIntroPanel != null) levelIntroPanel.SetActive(false);

        isLevelStarting = false;
        if (spawnerObject != null)
        {
            spawnerObject.SetActive(true);
        }

        introRoutine = null;
    }

    public void AddScore(int amount)
    {
        if (isGameOver || isLevelStarting) return;

        score += amount;
        if (score < 0) score = 0;
        UpdateUI();

        LevelConfig cfg = GetCurrentLevelConfig();
        bool hasTimedSurvival = cfg != null && cfg.levelDuration > 0f;

        if (!hasTimedSurvival && score >= targetScore)
        {
            WinGame();
        }
    }

    public void LoseLife(int amount)
    {
        if (isGameOver || isLevelStarting) return;

        lives -= amount;
        if (lives <= 0)
        {
            lives = 0;
            GameOver(playDeathAnimation: true, hideChef: false);
        }

        UpdateUI();
    }

    public void MissFruit()
    {
        if (isGameOver || isLevelStarting) return;

        missedFruits++;
        if (missedFruits >= maxMissedFruits)
        {
            GameOver(playDeathAnimation: false, hideChef: true);
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null) scoreText.text = "Puntos: " + score + " / " + targetScore;
        if (livesText != null) livesText.text = "Vidas: " + lives;
        if (missedText != null) missedText.text = "Frutas rotas: " + missedFruits + "/" + maxMissedFruits;
    }

    void SetGameplayHUDActive(bool active)
    {
        if (scoreText != null) scoreText.gameObject.SetActive(active);
        if (livesText != null) livesText.gameObject.SetActive(active);
        if (missedText != null) missedText.gameObject.SetActive(active);
    }

    void SetChefVisibleAndEnabled(bool active)
    {
        if (chefObject == null) return;

        chefObject.SetActive(active);

        SpriteRenderer[] renderers = chefObject.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr != null) sr.enabled = active;
        }

        ChefController chefCtrl = chefObject.GetComponent<ChefController>();
        if (chefCtrl != null)
        {
            chefCtrl.enabled = active;
            if (active)
            {
                chefCtrl.ReiniciarEstado();
            }
        }

        Animator[] animators = chefObject.GetComponentsInChildren<Animator>();
        foreach (Animator anim in animators)
        {
            if (anim != null)
            {
                anim.enabled = active;
                if (active)
                {
                    anim.updateMode = AnimatorUpdateMode.Normal;
                    anim.SetBool("EstaMuerto", false);
                }
            }
        }
    }

    void PrepareChefForBombDeath()
    {
        if (chefObject == null) return;

        chefObject.SetActive(true);

        SpriteRenderer[] renderers = chefObject.GetComponentsInChildren<SpriteRenderer>();
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr != null) sr.enabled = true;
        }

        Animator[] animators = chefObject.GetComponentsInChildren<Animator>();
        foreach (Animator anim in animators)
        {
            if (anim != null)
            {
                anim.enabled = true;
                anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
        }

        ChefController chefCtrl = chefObject.GetComponent<ChefController>();
        if (chefCtrl != null)
        {
            chefCtrl.Morir();
            chefCtrl.enabled = false;
        }
    }

    void ClearActiveFallingObjects()
    {
        FallingObject[] fallingObjects = FindObjectsByType<FallingObject>(FindObjectsSortMode.None);
        foreach (FallingObject obj in fallingObjects)
        {
            if (obj != null)
            {
                obj.gameObject.SetActive(false);
            }
        }
    }

    void HideFallingObjectsAndSpawner()
    {
        SetGameplayHUDActive(false);

        if (spawnerObject != null)
        {
            spawnerObject.SetActive(false);
        }

        ClearActiveFallingObjects();
    }

    void GameOver(bool playDeathAnimation, bool hideChef)
    {
        if (isGameOver) return;

        isGameOver = true;
        isLevelStarting = false;
        if (introRoutine != null)
        {
            StopCoroutine(introRoutine);
            introRoutine = null;
        }
        if (levelIntroPanel != null) levelIntroPanel.SetActive(false);

        HideFallingObjectsAndSpawner();

        if (hideChef)
        {
            SetChefVisibleAndEnabled(false);
        }
        else if (playDeathAnimation)
        {
            PrepareChefForBombDeath();
        }

        Time.timeScale = 0f;

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("GameOverPanel no está asignado en el GameManager.");
        }

        Debug.Log("🚨 ¡GAME OVER!");
    }

    void WinGame()
    {
        if (isGameOver) return;

        isGameOver = true;
        isLevelStarting = false;
        if (introRoutine != null)
        {
            StopCoroutine(introRoutine);
            introRoutine = null;
        }
        if (levelIntroPanel != null) levelIntroPanel.SetActive(false);

        HideFallingObjectsAndSpawner();
        SetChefVisibleAndEnabled(false);
        Time.timeScale = 0f;

        bool hasMoreLevels = levels != null && currentLevelIndex + 1 < levels.Length;

        if (winnerBackgroundImage != null)
        {
            winnerBackgroundImage.sprite = hasMoreLevels ? victoryWithNextSprite : victoryFinalSprite;
        }

        if (nextLevelButtonObject != null)
        {
            nextLevelButtonObject.SetActive(hasMoreLevels);
        }

        if (winnerPanel != null)
        {
            winnerPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("WinnerPanel no está asignado en el GameManager.");
        }

        Debug.Log("🏆 ¡NIVEL COMPLETADO!");
    }

    public void NextLevel()
    {
        Time.timeScale = 1f;

        if (levels != null && currentLevelIndex + 1 < levels.Length)
        {
            StartLevel(currentLevelIndex + 1);
        }
        else if (returnToMenuAfterFinalLevel && !string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            lives = initialLives;
            StartLevel(0);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        lives = initialLives;
        StartLevel(currentLevelIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
        else
        {
            Debug.LogWarning("No se ha configurado 'mainMenuSceneName' en el GameManager.");
        }
    }
}