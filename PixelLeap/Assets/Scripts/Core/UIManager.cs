using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Wires GameManager's events to on-screen UI: score/lives text and
/// win/game-over panels. Attach to a GameObject in your UI Canvas and
/// drag in the references in the Inspector.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text livesText;

    [Header("Panels")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject winPanel;

    private void OnEnable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnScoreChanged += HandleScoreChanged;
        GameManager.Instance.OnLivesChanged += HandleLivesChanged;
        GameManager.Instance.OnGameOver += HandleGameOver;
        GameManager.Instance.OnLevelComplete += HandleLevelComplete;
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null) return;
        GameManager.Instance.OnScoreChanged -= HandleScoreChanged;
        GameManager.Instance.OnLivesChanged -= HandleLivesChanged;
        GameManager.Instance.OnGameOver -= HandleGameOver;
        GameManager.Instance.OnLevelComplete -= HandleLevelComplete;
    }

    private void Start()
    {
        // Initialize HUD with starting values in case events fired before this subscribed.
        if (GameManager.Instance != null)
        {
            HandleScoreChanged(GameManager.Instance.Score);
            HandleLivesChanged(GameManager.Instance.Lives);
        }

        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
    }

    private void HandleScoreChanged(int score)
    {
        if (scoreText != null) scoreText.text = $"Score: {score}";
    }

    private void HandleLivesChanged(int lives)
    {
        if (livesText != null) livesText.text = $"Lives: {lives}";
    }

    private void HandleGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
    }

    private void HandleLevelComplete()
    {
        if (winPanel != null) winPanel.SetActive(true);
    }
}
