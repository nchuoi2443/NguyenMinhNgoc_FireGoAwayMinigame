using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelWin : Panel
{
    [System.Serializable]
    private class LevelStarsData
    {
        public int[] stars;
    }

    private const string LevelStarsPrefsKey = "FGA_LevelStars";

    [SerializeField] private TextMeshProUGUI currentStars;
    [SerializeField] private TextMeshProUGUI thisLevelStar;
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private Button btnNext;

    private int latestUsedMoves;
    private int latestMaxMoves;

    protected override void Awake()
    {
        base.Awake();

        if (btnNext != null)
        {
            btnNext.onClick.AddListener(OnClickNext);
        }
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.LevelLoaded += HandleLevelLoaded;
        GameManager.Instance.LevelWon += HandleLevelWon;
        GameEventBus.RuntimeInstance.RotationStateChanged += HandleRotationStateChanged;

        latestUsedMoves = 0;
        latestMaxMoves = GameManager.Instance != null ? Mathf.Max(1, GameManager.Instance.MaxRotateMoves) : 1;
        if (GameEventBus.RuntimeInstance.HasRotationState)
        {
            RotationStateChangedEvent state = GameEventBus.RuntimeInstance.LastRotationState;
            latestUsedMoves = Mathf.Max(0, state.UsedRotations);
            latestMaxMoves = Mathf.Max(1, state.MaxRotations);
        }

        UpdateLevelText(GameManager.Instance.CurrentLevelIndex);
        RefreshTotalStarsText();

        if (GameManager.Instance.IsLevelWon)
        {
            HandleLevelWon();
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.LevelLoaded -= HandleLevelLoaded;
        GameManager.Instance.LevelWon -= HandleLevelWon;

        if (GameEventBus.HasInstance)
        {
            GameEventBus.Instance.RotationStateChanged -= HandleRotationStateChanged;
        }
    }

    protected override void OnDestroy()
    {
        if (btnNext != null)
        {
            btnNext.onClick.RemoveListener(OnClickNext);
        }

        base.OnDestroy();
    }

    private void HandleLevelLoaded(int levelIndex)
    {
        UpdateLevelText(levelIndex);
        RefreshTotalStarsText();
        Hide();
    }

    private void HandleLevelWon()
    {
        UpdateLevelText(GameManager.Instance != null ? GameManager.Instance.CurrentLevelIndex : 0);
        int earnedStars = CalculateLevelStars(latestUsedMoves, latestMaxMoves);
        ApplyAndPersistStars(earnedStars);
        Show();
    }

    private void HandleRotationStateChanged(RotationStateChangedEvent value)
    {
        latestUsedMoves = Mathf.Max(0, value.UsedRotations);
        latestMaxMoves = Mathf.Max(1, value.MaxRotations);
    }

    private void OnClickNext()
    {
        GameManager.Instance?.LoadNextLevel();
    }

    private int CalculateLevelStars(int usedMoves, int maxMoves)
    {
        int stars = 1;
        float usageRatio = Mathf.Clamp01((float)Mathf.Max(0, usedMoves) / Mathf.Max(1, maxMoves));
        if (usageRatio <= 0.4f)
        {
            stars = 5;
        }
        else if (usageRatio <= 0.5f)
        {
            stars = 4;
        }
        else if (usageRatio <= 0.6f)
        {
            stars = 3;
        }
        else if (usageRatio <= 0.8f)
        {
            stars = 2;
        }

        return Mathf.Clamp(stars, 1, 5);
    }

    private void ApplyAndPersistStars(int earnedStars)
    {
        int levelCount = GetLevelCount();
        if (levelCount <= 0)
        {
            return;
        }

        int[] starsByLevel = LoadStarsArray(levelCount);
        int levelIndex = Mathf.Clamp(GameManager.Instance != null ? GameManager.Instance.CurrentLevelIndex : 0, 0, levelCount - 1);
        int oldStars = Mathf.Clamp(starsByLevel[levelIndex], 0, 5);
        int newStars = Mathf.Clamp(earnedStars, 1, 5);

        int totalStars = CalculateTotalStars(starsByLevel);
        if (newStars > oldStars)
        {
            starsByLevel[levelIndex] = newStars;
            SaveStarsArray(starsByLevel);
            totalStars = totalStars - oldStars + newStars;
        }

        if (thisLevelStar != null)
        {
            thisLevelStar.text = $"+{newStars}";
        }

        UpdateTotalStarsText(totalStars, levelCount);
    }

    private void RefreshTotalStarsText()
    {
        int levelCount = GetLevelCount();
        if (levelCount <= 0)
        {
            UpdateTotalStarsText(0, 0);
            return;
        }

        int[] starsByLevel = LoadStarsArray(levelCount);
        int totalStars = CalculateTotalStars(starsByLevel);
        UpdateTotalStarsText(totalStars, levelCount);

        if (thisLevelStar != null)
        {
            thisLevelStar.text = "+0";
        }
    }

    private void UpdateTotalStarsText(int totalStars, int levelCount)
    {
        if (currentStars == null)
        {
            return;
        }

        int totalPossible = Mathf.Max(0, levelCount) * 5;
        currentStars.text = $"{Mathf.Max(0, totalStars)}/{totalPossible}";
    }

    private void UpdateLevelText(int levelIndex)
    {
        if (txtLevel == null)
        {
            return;
        }

        txtLevel.text = (Mathf.Max(0, levelIndex) + 1).ToString();
    }

    private int[] LoadStarsArray(int levelCount)
    {
        int safeCount = Mathf.Max(0, levelCount);
        int[] result = new int[safeCount];
        string raw = PlayerPrefs.GetString(LevelStarsPrefsKey, string.Empty);
        if (string.IsNullOrEmpty(raw))
        {
            return result;
        }

        LevelStarsData data = JsonUtility.FromJson<LevelStarsData>(raw);
        if (data == null || data.stars == null)
        {
            return result;
        }

        int copyLength = Mathf.Min(result.Length, data.stars.Length);
        for (int i = 0; i < copyLength; i++)
        {
            result[i] = Mathf.Clamp(data.stars[i], 0, 5);
        }

        return result;
    }

    private void SaveStarsArray(int[] starsByLevel)
    {
        LevelStarsData data = new LevelStarsData
        {
            stars = starsByLevel
        };

        PlayerPrefs.SetString(LevelStarsPrefsKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private int CalculateTotalStars(int[] starsByLevel)
    {
        if (starsByLevel == null)
        {
            return 0;
        }

        int sum = 0;
        for (int i = 0; i < starsByLevel.Length; i++)
        {
            sum += Mathf.Clamp(starsByLevel[i], 0, 5);
        }

        return sum;
    }

    private int GetLevelCount()
    {
        if (LevelManager.Instance != null)
        {
            return Mathf.Max(0, LevelManager.Instance.LevelCount);
        }

        if (GameManager.Instance != null)
        {
            return Mathf.Max(GameManager.Instance.CurrentLevelIndex + 1, 1);
        }

        return 0;
    }
}
