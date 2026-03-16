using UnityEngine;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [Header("Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    [Header("Labels")]
    [SerializeField] private Text levelLabel;
    [SerializeField] private Text timerLabel;
    [SerializeField] private Text movesLabel;

    void OnEnable()
    {
        if (gameManager == null)
        {
            gameManager = GameManager.Instance;
        }

        if (gameManager == null)
        {
            return;
        }

        gameManager.LevelLoaded += HandleLevelLoaded;
        gameManager.LevelWon += HandleLevelWon;
        gameManager.LevelLost += HandleLevelLost;
        gameManager.TimerChanged += HandleTimerChanged;
        GameEventBus.RuntimeInstance.RotationStateChanged += HandleRotationStateChanged;

        HandleLevelLoaded(gameManager.CurrentLevelIndex);
    }

    void OnDisable()
    {
        if (gameManager == null)
        {
            return;
        }

        gameManager.LevelLoaded -= HandleLevelLoaded;
        gameManager.LevelWon -= HandleLevelWon;
        gameManager.LevelLost -= HandleLevelLost;
        gameManager.TimerChanged -= HandleTimerChanged;

        if (GameEventBus.HasInstance)
        {
            GameEventBus.Instance.RotationStateChanged -= HandleRotationStateChanged;
        }
    }

    public void OnClickRestart()
    {
        gameManager?.RestartLevel();
    }

    public void OnClickNextLevel()
    {
        gameManager?.LoadNextLevel();
    }

    public void OnClickPreviousLevel()
    {
        gameManager?.LoadPreviousLevel();
    }

    public void OnClickLoadLevel(int levelIndex)
    {
        if (gameManager == null)
        {
            return;
        }

        LevelManager levelManager = LevelManager.Instance;
        if (levelManager != null && !levelManager.IsLevelUnlocked(levelIndex))
        {
            return;
        }

        gameManager.LoadLevel(levelIndex);
    }

    public void OnClickBackToMenu()
    {
        HUDSystem.Instance?.Show<PanelHome>(hideOthers: true);
    }

    void HandleLevelLoaded(int index)
    {
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        if (levelLabel != null) levelLabel.text = $"Level {index + 1}";
    }

    void HandleLevelWon()
    {
        if (winPanel != null) winPanel.SetActive(true);
    }

    void HandleLevelLost()
    {
        if (losePanel != null) losePanel.SetActive(true);
    }

    void HandleTimerChanged(float value)
    {
        if (timerLabel == null)
        {
            return;
        }

        int total = Mathf.CeilToInt(Mathf.Max(0f, value));
        int minutes = total / 60;
        int seconds = total % 60;
        timerLabel.text = $"{minutes:00}:{seconds:00}";
    }

    void HandleRotationStateChanged(RotationStateChangedEvent value)
    {
        if (movesLabel != null)
        {
            movesLabel.text = $"Moves: {Mathf.Max(0, value.LeftRotations)}";
        }
    }
}
