using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Core game loop: tracks round timer, score, high score persistence, and game state
// Singleton that broadcasts events so UI/spawners stay decoupled from each other
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configuration")]
    [SerializeField] private GameConfigSO gameConfig;

    public GameConfigSO Config => gameConfig;
    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }
    public float RemainingTime { get; private set; }
    public bool IsPlaying { get; private set; }
    public bool IsNewHighScore { get; private set; }

    // Events for decoupled UI & spawners - subscribe without tight coupling
    public event Action<int> OnScoreChanged;
    public event Action<int> OnHighScoreChanged;
    public event Action<float> OnTimerUpdated;
    public event Action OnGameOver;

    private void Awake()
    {
        // Standard singleton pattern with DontDestroyOnLoad would go here, but intentionally kept simple per scene
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        StartGame();
    }

    public void StartGame()
    {
        CurrentScore = 0;
        IsNewHighScore = false;
        HighScore = SaveSystem.LoadHighScore();  // Pull persisted high score from encrypted save file
        RemainingTime = gameConfig != null ? gameConfig.roundDuration : 60f;
        IsPlaying = true;

        // Notify all listeners so UI and spawners sync state without hard references
        OnScoreChanged?.Invoke(CurrentScore);
        OnHighScoreChanged?.Invoke(HighScore);
        OnTimerUpdated?.Invoke(RemainingTime);
    }

    private void Update()
    {
        if (!IsPlaying) return;

        RemainingTime -= Time.deltaTime;
        if (RemainingTime <= 0f)
        {
            RemainingTime = 0f;
            EndGame();
        }

        // Tick timer every frame so HUD displays smoothly
        OnTimerUpdated?.Invoke(RemainingTime);
    }

    public void AddScore(int amount)
    {
        // Only allow scoring during active gameplay (Bullet.OnHit calls this)
        if (!IsPlaying) return;

        CurrentScore += amount;
        OnScoreChanged?.Invoke(CurrentScore);

        // Check if we beat the old high score, save it, and show badge
        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            IsNewHighScore = true;
            SaveSystem.SaveHighScore(HighScore);
            OnHighScoreChanged?.Invoke(HighScore);
        }
    }

    private void EndGame()
    {
        IsPlaying = false;
        OnGameOver?.Invoke();  // HUD and spawners listen to stop their updates
    }

    public void RestartGame()
    {
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        AudioManager.Instance?.PlayUIClick();
        SceneManager.LoadScene("MainMenu");
    }
}
