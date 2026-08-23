using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public bool isGameOver = false;
    public AudioSource bgmSource;

    [Header("UI Elements")]
    public TMP_Text highScoreText;
    public TMP_Text currentScoreText;
    public GameObject gameOverPanel;

    // ENCAPSULATION: Core game states and scores are kept strictly private so other objects cannot accidentally break the logic.
    private int currentScore = 0;
    private int highScore = 0;
    private string highScoreName = "None";
    private string currentPlayerName = "Pilot";

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        currentPlayerName = PlayerPrefs.GetString("CurrentPlayerName", "Pilot");
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        highScoreName = PlayerPrefs.GetString("HighScoreName", "None");

        UpdateScoreUI();
    }

    public void AddScore(int points)
    {
        if (isGameOver) return;
        currentScore += points;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (currentScoreText != null)
            currentScoreText.text = $"{currentPlayerName}: {currentScore}";

        if (highScoreText != null)
            highScoreText.text = $"High Score: {highScoreName} - {highScore}";
    }

    public void EndGame()
    {
        isGameOver = true;
        
        if (bgmSource != null)
            bgmSource.Stop();

        // ABSTRACTION: The GameManager gathers all Targets and tells them to stop, without caring about what type they are.
        Target[] allEnemies = FindObjectsByType<Target>(FindObjectsSortMode.None);
        foreach (Target enemy in allEnemies)
        {
            enemy.StopMoving();
        }

        if (currentScore > highScore)
        {
            highScore = currentScore;
            highScoreName = currentPlayerName;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.SetString("HighScoreName", highScoreName);
            PlayerPrefs.Save();
        }

        UpdateScoreUI();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("Main");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}