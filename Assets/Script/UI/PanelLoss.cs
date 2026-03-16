using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelLoss : Panel
{
    [System.Serializable]
    private class LevelStarsData
    {
        public int[] stars;
    }

    private const string LevelStarsPrefsKey = "FGA_LevelStars";

    [SerializeField] private TextMeshProUGUI currentStars;
    [SerializeField] private TextMeshProUGUI txtLevel;
    [SerializeField] private Button btnReplay;
    [SerializeField] private Button btnHome;

    protected override void Awake()
    {
        base.Awake();

        if (btnReplay != null)
        {
            btnReplay.onClick.AddListener(OnClickReplay);
        }

        if (btnHome != null)
        {
            btnHome.onClick.AddListener(OnClickHome);
        }
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.LevelLoaded += HandleLevelLoaded;
        GameManager.Instance.LevelLost += HandleLevelLost;

        UpdateLevelText(GameManager.Instance.CurrentLevelIndex);
        RefreshTotalStarsText();

        if (GameManager.Instance.IsLevelLost)
        {
            HandleLevelLost();
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.LevelLoaded -= HandleLevelLoaded;
        GameManager.Instance.LevelLost -= HandleLevelLost;
    }

    protected override void OnDestroy()
    {
        if (btnReplay != null)
        {
            btnReplay.onClick.RemoveListener(OnClickReplay);
        }

        if (btnHome != null)
        {
            btnHome.onClick.RemoveListener(OnClickHome);
        }

        base.OnDestroy();
    }

    private void HandleLevelLoaded(int levelIndex)
    {
        UpdateLevelText(levelIndex);
        RefreshTotalStarsText();
        Hide();
    }

    private void HandleLevelLost()
    {
        UpdateLevelText(GameManager.Instance != null ? GameManager.Instance.CurrentLevelIndex : 0);
        RefreshTotalStarsText();
        Show();
    }

    private void OnClickReplay()
    {
        GameManager.Instance?.RestartLevel();
    }

    private void OnClickHome()
    {
        HUDSystem.Instance?.Show<PanelHome>(hideOthers: true);
        Hide();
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
