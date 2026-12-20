using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// In-game HUD that displays real-time score, high score, and countdown timer
// Subscribes to GameManager events so updates propagate automatically without hard coupling
// Shows results panel with final score and "New High Score!" badge on game over
public class GameplayHUD : MonoBehaviour
{
    [Header("HUD Texts")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;

    [Header("Results Panel")]
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text resultsHighScoreText;
    [SerializeField] private GameObject newHighScoreBadge;

    private void Start()
    {
        // Hide results at start
        if (resultsPanel != null) resultsPanel.SetActive(false);
        if (newHighScoreBadge != null) newHighScoreBadge.SetActive(false);

        // Subscribe to GameManager events for decoupled updates
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnScoreChanged += UpdateScore;
            GameManager.Instance.OnHighScoreChanged += UpdateHighScore;
            GameManager.Instance.OnTimerUpdated += UpdateTimer;
            GameManager.Instance.OnGameOver += ShowResults;

            // Initialize HUD with current state
            UpdateScore(GameManager.Instance.CurrentScore);
            UpdateHighScore(GameManager.Instance.HighScore);
            UpdateTimer(GameManager.Instance.RemainingTime);
        }
    }

    private void OnDestroy()
    {
        // Clean up event subscriptions to avoid null reference errors
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnScoreChanged -= UpdateScore;
        GameManager.Instance.OnHighScoreChanged -= UpdateHighScore;
        GameManager.Instance.OnTimerUpdated -= UpdateTimer;
        GameManager.Instance.OnGameOver -= ShowResults;
    }

    // Score changes when target gets hit
    private void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
    }

    // High score updated if current run beats it
    private void UpdateHighScore(int highScore)
    {
        if (highScoreText != null) highScoreText.text = $"High Score: {highScore}";
    }

    // Timer ticks every frame - red text when time is low to alert player
    private void UpdateTimer(float remaining)
    {
        if (timerText != null)
        {
            int seconds = Mathf.CeilToInt(remaining);
            timerText.text = $"Time: {seconds}s";
            timerText.color = seconds <= 10 ? Color.red : Color.white;  // Warning color when low on time
        }
    }

    // Round ended - show results panel with final score, high score, and achievement badge
    private void ShowResults()
    {
        if (resultsPanel != null) resultsPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = $"Score: {GameManager.Instance.CurrentScore}";
        if (resultsHighScoreText != null) resultsHighScoreText.text = $"High Score: {GameManager.Instance.HighScore}";
        if (newHighScoreBadge != null) newHighScoreBadge.SetActive(GameManager.Instance.IsNewHighScore);  // Show badge if new high score
    }

    // Results panel buttons
    public void OnRestartClicked()
    {
        GameManager.Instance?.RestartGame();
    }

    public void OnMainMenuClicked()
    {
        GameManager.Instance?.ReturnToMainMenu();
    }
}
