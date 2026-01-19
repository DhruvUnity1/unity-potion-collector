using UnityEngine;
using System;

[CreateAssetMenu(fileName = "GameEvent", menuName = "Events/Game Event")]
public class GameEvent : ScriptableObject
{
    private event Action<GameEventData> OnEventRaised;

    public void Raise(GameEventData data)
    {
        OnEventRaised?.Invoke(data);
    }

    public void Subscribe(Action<GameEventData> listener)
    {
        OnEventRaised += listener;
    }

    public void Unsubscribe(Action<GameEventData> listener)
    {
        OnEventRaised -= listener;
    }
}

[Serializable]
public class GameEventData
{
    public string eventType;
    public float timestamp;
    public string sessionId;
    public string potionType;
    public Vector3 position;
    public int scoreValue;
    public int newScore;
    public int scoreDelta;
    public string operationType;
    public bool success;
    public string[] topScores;

    public GameEventData(string type)
    {
        eventType = type;
        timestamp = Time.time;
    }
}