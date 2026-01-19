using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI sessionIdText;
    [SerializeField] private TextMeshProUGUI leaderboardText;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private Button pauseButton;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button endGameButton;
    [SerializeField] private Button loadLeaderboardButton;

    [Header("Events")]
    [SerializeField] private GameEvent gameStartedEvent;
    [SerializeField] private GameEvent gamePausedEvent;
    [SerializeField] private GameEvent gameResumedEvent;
    [SerializeField] private GameEvent gameEndedEvent;
    [SerializeField] private GameEvent scoreUpdatedEvent;
    [SerializeField] private GameEvent leaderboardLoadedEvent;
    [SerializeField] private GameEvent potionCollectedEvent;

    void Start()
    {
        SubscribeToEvents();
        SetupButtons();
        UpdateScoreUI(0);
    }

    void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    void SubscribeToEvents()
    {
        gameStartedEvent.Subscribe(OnGameStarted);
        gamePausedEvent.Subscribe(OnGamePaused);
        gameResumedEvent.Subscribe(OnGameResumed);
        gameEndedEvent.Subscribe(OnGameEnded);
        scoreUpdatedEvent.Subscribe(OnScoreUpdated);
        leaderboardLoadedEvent.Subscribe(OnLeaderboardLoaded);
        potionCollectedEvent.Subscribe(OnPotionCollected);
    }

    void UnsubscribeFromEvents()
    {
        gameStartedEvent.Unsubscribe(OnGameStarted);
        gamePausedEvent.Unsubscribe(OnGamePaused);
        gameResumedEvent.Unsubscribe(OnGameResumed);
        gameEndedEvent.Unsubscribe(OnGameEnded);
        scoreUpdatedEvent.Unsubscribe(OnScoreUpdated);
        leaderboardLoadedEvent.Unsubscribe(OnLeaderboardLoaded);
        potionCollectedEvent.Unsubscribe(OnPotionCollected);
    }

    void SetupButtons()
    {
        pauseButton?.onClick.AddListener(() => GameManager.Instance.PauseGame());
        resumeButton?.onClick.AddListener(() => GameManager.Instance.ResumeGame());
        endGameButton?.onClick.AddListener(() => GameManager.Instance.EndGame());
        loadLeaderboardButton?.onClick.AddListener(() => FirebaseManager.Instance.LoadTopScores());

        if (pausePanel) pausePanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    void OnGameStarted(GameEventData data)
    {
        if (sessionIdText) sessionIdText.text = "Session: " + data.sessionId.Substring(0, 8);
        Debug.Log($"[UI] Game Started - Session: {data.sessionId}");
    }

    void OnGamePaused(GameEventData data)
    {
        if (pausePanel) pausePanel.SetActive(true);
        Debug.Log($"[UI] Game Paused at {data.timestamp}");
    }

    void OnGameResumed(GameEventData data)
    {
        if (pausePanel) pausePanel.SetActive(false);
        Debug.Log($"[UI] Game Resumed at {data.timestamp}");
    }

    void OnGameEnded(GameEventData data)
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        Debug.Log($"[UI] Game Ended - Final Score: {data.newScore}");
    }

    void OnScoreUpdated(GameEventData data)
    {
        UpdateScoreUI(data.newScore);
        Debug.Log($"[UI] Score Updated: {data.newScore} (+{data.scoreDelta})");
    }

    void OnLeaderboardLoaded(GameEventData data)
    {
        if (leaderboardText && data.topScores != null)
        {
            leaderboardText.text = "Top Scores:\n" + string.Join("\n", data.topScores);
        }
        Debug.Log($"[UI] Leaderboard Loaded with {data.topScores?.Length ?? 0} entries");
    }

    void OnPotionCollected(GameEventData data)
    {
        Debug.Log($"[UI] Potion Collected: {data.potionType} (+{data.scoreValue})");
    }

    void UpdateScoreUI(int score)
    {
        if (scoreText) scoreText.text = "Score: " + score;
    }
}