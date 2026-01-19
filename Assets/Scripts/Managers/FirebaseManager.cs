using UnityEngine;
using Firebase;
using Firebase.Database;
using Firebase.Analytics;
using System;
using System.Collections;
using System.Collections.Generic;

public class FirebaseManager : MonoBehaviour
{
    public static FirebaseManager Instance { get; private set; }

    [Header("Events")]
    [SerializeField] private GameEvent firebaseSyncStartedEvent;
    [SerializeField] private GameEvent firebaseSyncCompletedEvent;
    [SerializeField] private GameEvent leaderboardLoadedEvent;

    private DatabaseReference databaseRef;
    private bool isFirebaseReady = false;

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
        StartCoroutine(InitializeFirebase());
    }

    IEnumerator InitializeFirebase()
    {
        Debug.Log("Starting Firebase initialization...");

        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();
        while (!dependencyTask.IsCompleted)
            yield return null;

        if (dependencyTask.Result != DependencyStatus.Available)
        {
            Debug.LogError("Could not resolve Firebase dependencies: " + dependencyTask.Result);
            yield break;
        }

        Debug.Log("Firebase dependencies resolved");

        FirebaseApp app;
        try
        {
            var options = new AppOptions
            {
                DatabaseUrl = new Uri("https://potioncollector-f79fa-default-rtdb.firebaseio.com/")
            };

            app = FirebaseApp.Create(options, "DatabaseApp");
        }
        catch (Exception)
        {
            app = FirebaseApp.GetInstance("DatabaseApp");
        }

        databaseRef = FirebaseDatabase.GetInstance(app).RootReference;

        yield return new WaitForSeconds(0.5f);

        isFirebaseReady = true;
        Debug.Log("Firebase initialized successfully with explicit DatabaseApp");

        databaseRef.Child("proof")
            .SetValueAsync("Firebase DB works")
            .ContinueWith(task =>
            {
                if (task.IsCompleted)
                    Debug.Log("DATABASE WRITE CONFIRMED");
                else
                    Debug.LogError("DATABASE WRITE FAILED");
            });

        yield return StartCoroutine(SetInitialUserProperties());
    }

    IEnumerator SetInitialUserProperties()
    {
        yield return new WaitForSeconds(0.5f);

        LogUserProperty("last_active_date", DateTime.Now.ToString("yyyy-MM-dd"));
        LogUserProperty("player_level", 1);

        int sessionCount = PlayerPrefs.GetInt("SessionCount", 0);
        LogUserProperty("session_count", sessionCount);
    }

    public void SaveGameSession(string sessionId, float startTime, float endTime, int score)
    {
        if (!isFirebaseReady)
        {
            Debug.LogWarning("Firebase not ready, skipping SaveGameSession");
            return;
        }

        RaiseFirebaseEvent("SaveSession", true);

        GameSessionData session = new GameSessionData
        {
            sessionId = sessionId,
            startTime = startTime,
            endTime = endTime,
            score = score,
            timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        string json = JsonUtility.ToJson(session);

        databaseRef.Child("sessions").Child(sessionId).SetRawJsonValueAsync(json).ContinueWith(task =>
        {
            bool success = task.IsCompleted && !task.IsFaulted;

            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                RaiseFirebaseEvent("SaveSession", false, success);

                if (success)
                {
                    SaveHighScore(score);
                    Debug.Log("Session saved successfully");
                }
                else
                {
                    Debug.LogError("Failed to save session");
                }
            });
        });
    }

    void SaveHighScore(int score)
    {
        if (!isFirebaseReady)
        {
            Debug.LogWarning("Firebase not ready for SaveHighScore");
            return;
        }

        string userId = SystemInfo.deviceUniqueIdentifier;
        Debug.Log("Saving high score: " + score + " for user: " + userId);

        databaseRef.Child("highscores").Child(userId).SetValueAsync(score).ContinueWith(task =>
        {
            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                if (task.IsCompleted && !task.IsFaulted)
                {
                    Debug.Log("High score saved successfully");
                }
                else
                {
                    Debug.LogError("Failed to save high score");
                }
            });
        });
    }

    public void LoadTopScores()
    {
        if (!isFirebaseReady)
        {
            Debug.LogWarning("Firebase not ready, skipping LoadTopScores");
            return;
        }

        RaiseFirebaseEvent("LoadLeaderboard", true);

        databaseRef.Child("highscores").OrderByValue().LimitToLast(5).GetValueAsync().ContinueWith(task =>
        {
            UnityMainThreadDispatcher.Instance().Enqueue(() =>
            {
                if (task.IsCompleted && !task.IsFaulted)
                {
                    List<string> topScores = new List<string>();

                    foreach (var child in task.Result.Children)
                    {
                        topScores.Add(child.Key + ": " + child.Value);
                    }

                    topScores.Reverse();

                    GameEventData data = new GameEventData("LeaderboardLoaded")
                    {
                        topScores = topScores.ToArray()
                    };

                    if (leaderboardLoadedEvent != null)
                    {
                        leaderboardLoadedEvent.Raise(data);
                    }

                    RaiseFirebaseEvent("LoadLeaderboard", false, true);
                    Debug.Log("Leaderboard loaded with " + topScores.Count + " entries");
                }
                else
                {
                    RaiseFirebaseEvent("LoadLeaderboard", false, false);
                    Debug.LogError("Failed to load leaderboard");
                }
            });
        });
    }

    public void LogUserProperty(string propertyName, object value)
    {
        try
        {
            FirebaseAnalytics.SetUserProperty(propertyName, value.ToString());
            Debug.Log("User property set: " + propertyName + " = " + value);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Failed to set user property: " + e.Message);
        }
    }

    void RaiseFirebaseEvent(string operation, bool isStarting, bool success = false)
    {
        GameEventData data = new GameEventData(isStarting ? "FirebaseSyncStarted" : "FirebaseSyncCompleted")
        {
            operationType = operation,
            success = success
        };

        if (isStarting && firebaseSyncStartedEvent != null)
        {
            firebaseSyncStartedEvent.Raise(data);
        }
        else if (!isStarting && firebaseSyncCompletedEvent != null)
        {
            firebaseSyncCompletedEvent.Raise(data);
        }
    }
}

[Serializable]
public class GameSessionData
{
    public string sessionId;
    public float startTime;
    public float endTime;
    public int score;
    public string timestamp;
}

public class UnityMainThreadDispatcher : MonoBehaviour
{
    private static UnityMainThreadDispatcher _instance = null;
    private Queue<Action> _executionQueue = new Queue<Action>();

    public void Update()
    {
        lock (_executionQueue)
        {
            while (_executionQueue.Count > 0)
            {
                _executionQueue.Dequeue().Invoke();
            }
        }
    }

    public void Enqueue(Action action)
    {
        lock (_executionQueue)
        {
            _executionQueue.Enqueue(action);
        }
    }

    public static UnityMainThreadDispatcher Instance()
    {
        if (_instance == null)
        {
            GameObject go = new GameObject("UnityMainThreadDispatcher");
            _instance = go.AddComponent<UnityMainThreadDispatcher>();
            DontDestroyOnLoad(go);
        }
        return _instance;
    }
}