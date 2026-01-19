# Potion Collector

A 3D mobile game for Android where players tap to collect randomly spawning potions. Built as a technical demonstration of event-driven architecture, Firebase integration, and dynamic asset loading.

## About

This is a hyper-casual collection game where potions appear randomly in a 3D space. Players tap potions before they disappear to increase their score. All game data syncs to Firebase, and potion assets are loaded dynamically using Unity Addressables.

## Tech Stack

- **Unity:** 6.1 (6000.1.0f1)
- **Platform:** Android (API 23+)
- **Backend:** Firebase Realtime Database + Analytics
- **Asset Management:** Unity Addressables (remote hosting)
- **Architecture:** Event-driven with ScriptableObjects

## Key Features

**Event System**
- 10 custom events handle all game logic
- Complete decoupling between game systems
- Events: GameStarted, PotionCollected, ScoreUpdated, FirebaseSync, etc.

**Firebase Integration**
- Realtime Database stores sessions and high scores
- Firebase Analytics tracks user properties
- Properties tracked: session_count, preferred_potion_type, player_level, last_active_date

**Addressables**
- 3 potion types loaded remotely
- Hosted on Bunny.net CDN
- Enables remote content updates without app rebuild

**Custom Tools**
- ScriptableObject inspector for potion configuration
- Easy editing of potion properties (name, score value, color, description)


## Firebase Setup

**Database Structure:**
```
https://potioncollector-f79fa-default-rtdb.firebaseio.com/
├── highscores/
│   └── {deviceId}: score (e.g., 110)
├── proof: "Firebase DB works"
└── sessions/
    └── {sessionId}/
        ├── endTime: float
        ├── score: int
        ├── sessionId: string
        ├── startTime: float
        └── timestamp: "YYYY-MM-DD HH:MM:SS"
```

**Database URL:** https://potioncollector-f79fa-default-rtdb.firebaseio.com/


## How It Works

**Game Flow:**
1. GameManager starts session, generates unique ID
2. PotionSpawner loads prefabs from Addressables every 2 seconds
3. Player taps potion → fires PotionCollected event
4. GameManager updates score → fires ScoreUpdated event
5. UIManager listens to events and updates display
6. On game end → FirebaseManager saves session data

**Event Flow Example:**
```
User taps potion
→ Potion.OnMouseDown()
→ Raises PotionCollectedEvent
→ GameManager.AddScore() listens
→ Raises ScoreUpdatedEvent
→ UIManager.OnScoreUpdated() listens
→ Updates UI
→ FirebaseManager logs preferred_potion_type
```

## Requirements

- Unity 6.1+
- Android SDK (API 24+)
- Firebase Unity SDK (Database + Analytics)
- Unity Addressables package
- TextMeshPro

## Notes

Built for technical interview assignment. Demonstrates clean code architecture, modern Unity practices, and backend integration.

---

**Developer:** Dhruv M
**Date:** January 2025