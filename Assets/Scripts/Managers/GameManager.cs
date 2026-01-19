using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Events")]
    [SerializeField] private GameEvent gameStartedEvent;
    [SerializeField] private GameEvent gamePausedEvent;
    [SerializeField] private GameEvent gameResumedEvent;
    [SerializeField] private GameEvent gameEndedEvent;
    [SerializeField] private GameEvent scoreUpdatedEvent;

    [Header("Game Settings")]
    public int currentScore = 0;
    public string sessionId;
    public bool isGameActive = false;

    private float sessionStartTime;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Invoke("StartGame", 2f);
    }

    public void StartGame()
    {
        sessionId = Guid.NewGuid().ToString();
        sessionStartTime = Time.time;
        currentScore = 0;
        isGameActive = true;

        GameEventData data = new GameEventData("GameStarted")
        {
            sessionId = sessionId,
            timestamp = sessionStartTime
        };
        if (gameStartedEvent != null)
        {
            gameStartedEvent.Raise(data);
        }

        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.LogUserProperty("session_count", PlayerPrefs.GetInt("SessionCount", 0) + 1);
        }
        PlayerPrefs.SetInt("SessionCount", PlayerPrefs.GetInt("SessionCount", 0) + 1);
    }

    public void PauseGame()
    {
        isGameActive = false;
        Time.timeScale = 0;

        GameEventData data = new GameEventData("GamePaused")
        {
            timestamp = Time.realtimeSinceStartup
        };
        if (gamePausedEvent != null)
        {
            gamePausedEvent.Raise(data);
        }
    }

    public void ResumeGame()
    {
        isGameActive = true;
        Time.timeScale = 1;

        GameEventData data = new GameEventData("GameResumed")
        {
            timestamp = Time.realtimeSinceStartup
        };
        if (gameResumedEvent != null)
        {
            gameResumedEvent.Raise(data);
        }
    }

    public void EndGame()
    {
        isGameActive = false;

        GameEventData data = new GameEventData("GameEnded")
        {
            timestamp = Time.time,
            newScore = currentScore
        };
        if (gameEndedEvent != null)
        {
            gameEndedEvent.Raise(data);
        }

        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.SaveGameSession(sessionId, sessionStartTime, Time.time, currentScore);
        }
    }

    public void AddScore(int value, string potionType)
    {
        int oldScore = currentScore;
        currentScore += value;

        GameEventData data = new GameEventData("ScoreUpdated")
        {
            newScore = currentScore,
            scoreDelta = value,
            potionType = potionType
        };
        if (scoreUpdatedEvent != null)
        {
            scoreUpdatedEvent.Raise(data);
        }

        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.LogUserProperty("preferred_potion_type", potionType);
        }
    }
}