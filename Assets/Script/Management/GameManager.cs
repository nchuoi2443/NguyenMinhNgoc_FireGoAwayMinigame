using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private Transform levelRoot;

    [Header("Flow")]
    [SerializeField] private bool autoLoadLevelOnStart = true;
    [SerializeField] private bool useLoseTimer = false;
    [SerializeField] private float loseAfterSeconds = 120f;
    [SerializeField] private int maxRotateMoves = 20;

    [Header("Scene")]
    [SerializeField] private string gameplaySceneName = "Gameplay";
    [SerializeField] private string menuSceneName = "Menu";

    private GridManager activeGrid;
    private bool isLevelWon;
    private bool isLevelLost;
    private float remainingTime;
    private int remainingMoves;

    public event System.Action<int> LevelLoaded;
    public event System.Action LevelWon;
    public event System.Action LevelLost;
    public event System.Action<float> TimerChanged;
    public event System.Action<int> RemainingMovesChanged;

    public GridManager ActiveGrid => activeGrid;
    public int CurrentLevelIndex => levelManager != null ? levelManager.CurrentLevelIndex : 0;
    public bool IsLevelWon => isLevelWon;
    public bool IsLevelLost => isLevelLost;
    public int RemainingMoves => remainingMoves;
    public int MaxRotateMoves => Mathf.Max(0, maxRotateMoves);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        if (!autoLoadLevelOnStart || levelManager == null)
        {
            return;
        }

        if (!string.IsNullOrEmpty(gameplaySceneName) && SceneManager.GetActiveScene().name != gameplaySceneName)
        {
            return;
        }

        LoadLevel(levelManager.CurrentLevelIndex);
    }

    void Update()
    {
        if (!useLoseTimer || isLevelWon || isLevelLost || activeGrid == null)
        {
            return;
        }

        remainingTime -= Time.deltaTime;
        TimerChanged?.Invoke(Mathf.Max(0f, remainingTime));

        if (remainingTime <= 0f)
        {
            MarkLose();
        }
    }

    public void StartLevelFromMenu(int levelIndex)
    {
        if (levelManager == null)
        {
            return;
        }

        LoadLevel(levelIndex);
        HUDSystem.Instance?.Show<PanelGamePlay>(hideOthers: true, asPopUp: false);
    }

    public void LoadMenuScene()
    {
        if (string.IsNullOrEmpty(menuSceneName))
        {
            return;
        }

        SceneManager.LoadScene(menuSceneName);
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelManager == null)
        {
            return;
        }

        GridManager prefab = levelManager.GetLevelPrefab(levelIndex);
        if (prefab == null)
        {
            return;
        }

        int resolvedIndex = Mathf.Clamp(levelIndex, 0, Mathf.Max(0, levelManager.LevelCount - 1));
        if (!levelManager.IsLevelUnlocked(resolvedIndex))
        {
            resolvedIndex = Mathf.Clamp(levelManager.UnlockedLevelCount - 1, 0, Mathf.Max(0, levelManager.LevelCount - 1));
            prefab = levelManager.GetLevelPrefab(resolvedIndex);
            if (prefab == null)
            {
                return;
            }
        }

        CleanupActiveLevel();

        Transform root = levelRoot != null ? levelRoot : transform;
        activeGrid = Instantiate(prefab, root);
        activeGrid.WaterFlowRecalculated += HandleWaterFlowRecalculated;

        levelManager.SetCurrentLevelIndex(resolvedIndex);
        ResetLevelState(resolvedIndex);
        activeGrid.RecalculateWaterFlow();
        LevelLoaded?.Invoke(resolvedIndex);
    }

    public void RestartLevel()
    {
        LoadLevel(CurrentLevelIndex);
    }

    public void LoadNextLevel()
    {
        if (levelManager == null)
        {
            return;
        }

        int next = Mathf.Clamp(CurrentLevelIndex + 1, 0, Mathf.Max(0, levelManager.LevelCount - 1));
        LoadLevel(next);
    }

    public void LoadPreviousLevel()
    {
        if (levelManager == null)
        {
            return;
        }

        int prev = Mathf.Clamp(CurrentLevelIndex - 1, 0, Mathf.Max(0, levelManager.LevelCount - 1));
        LoadLevel(prev);
    }

    public void MarkLose()
    {
        if (isLevelWon || isLevelLost)
        {
            return;
        }

        isLevelLost = true;
        GameEventBus.RuntimeInstance.PublishLevelLost(new LevelLostEvent(activeGrid));
        LevelLost?.Invoke();
    }

    void HandleWaterFlowRecalculated(GridManager grid)
    {
        if (grid == null || grid != activeGrid || isLevelWon || isLevelLost)
        {
            return;
        }

        if (!grid.IsLevelWon)
        {
            return;
        }

        isLevelWon = true;
        if (levelManager != null)
        {
            levelManager.UnlockLevel(CurrentLevelIndex + 1);
        }

        LevelWon?.Invoke();
    }

    void CleanupActiveLevel()
    {
        if (activeGrid == null)
        {
            return;
        }

        activeGrid.WaterFlowRecalculated -= HandleWaterFlowRecalculated;
        Destroy(activeGrid.gameObject);
        activeGrid = null;
    }

    void ResetLevelState(int levelIndex)
    {
        isLevelWon = false;
        isLevelLost = false;

        remainingTime = Mathf.Max(1f, loseAfterSeconds);
        TimerChanged?.Invoke(remainingTime);

        int rotateLimit = levelManager != null ? levelManager.GetLevelRotateMax(levelIndex) : maxRotateMoves;
        remainingMoves = Mathf.Max(0, rotateLimit);
        RemainingMovesChanged?.Invoke(remainingMoves);
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        CleanupActiveLevel();
    }
}
