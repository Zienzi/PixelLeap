using System;
using UnityEngine;

/// <summary>
/// Central place for score, lives, and the current respawn point.
/// A simple singleton so any script can call GameManager.Instance without
/// wiring up references everywhere.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Starting Values")]
    [SerializeField] private int startingLives = 3;

    public int Score { get; private set; }
    public int Lives { get; private set; }

    /// <summary>Raised whenever score changes, so UI can update without polling every frame.</summary>
    public event Action<int> OnScoreChanged;
    /// <summary>Raised whenever lives change.</summary>
    public event Action<int> OnLivesChanged;
    /// <summary>Raised when lives hit zero.</summary>
    public event Action OnGameOver;
    /// <summary>Raised when the win condition (e.g. reaching the level goal) is met.</summary>
    public event Action OnLevelComplete;

    private Vector3 respawnPoint;

    private void Awake()
    {
        // Simple singleton: keep the first one, destroy any duplicates.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Score = 0;
        Lives = startingLives;
    }

    public void SetRespawnPoint(Vector3 position) => respawnPoint = position;

    public Vector3 GetRespawnPoint() => respawnPoint;

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }

    public void LoseLife()
    {
        Lives = Mathf.Max(0, Lives - 1);
        OnLivesChanged?.Invoke(Lives);

        if (Lives <= 0)
        {
            OnGameOver?.Invoke();
        }
    }

    public void CompleteLevel()
    {
        OnLevelComplete?.Invoke();
    }
}
