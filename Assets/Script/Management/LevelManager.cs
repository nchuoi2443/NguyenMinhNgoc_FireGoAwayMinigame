using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    private const string UnlockedLevelKey = "FGA_UnlockedLevelCount";
    private const string CurrentLevelKey = "FGA_CurrentLevelIndex";

    [SerializeField] private LevelDatabaseSO levelDatabase;
    [SerializeField] private List<GridManager> fallbackLevelPrefabs = new();
    [SerializeField] private int fallbackRotateMax = 20;
    [SerializeField] private int defaultUnlockedLevelCount = 1;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public int LevelCount
    {
        get
        {
            if (levelDatabase != null)
            {
                return levelDatabase.LevelCount;
            }

            return fallbackLevelPrefabs != null ? fallbackLevelPrefabs.Count : 0;
        }
    }

    public int UnlockedLevelCount
    {
        get
        {
            int fallbackDefault = levelDatabase != null ? levelDatabase.DefaultUnlockedLevelCount : defaultUnlockedLevelCount;
            int fallback = Mathf.Clamp(fallbackDefault, 1, Mathf.Max(1, LevelCount));
            int saved = PlayerPrefs.GetInt(UnlockedLevelKey, fallback);
            return Mathf.Clamp(saved, 1, Mathf.Max(1, LevelCount));
        }
    }

    public int CurrentLevelIndex
    {
        get
        {
            int saved = PlayerPrefs.GetInt(CurrentLevelKey, 0);
            return GetValidLevelIndex(saved);
        }
    }

    public GridManager GetLevelPrefab(int levelIndex)
    {
        if (LevelCount == 0)
        {
            return null;
        }

        int index = GetValidLevelIndex(levelIndex);
        if (levelDatabase != null)
        {
            return levelDatabase.GetLevelPrefab(index);
        }

        return fallbackLevelPrefabs[index];
    }

    public bool IsLevelUnlocked(int levelIndex)
    {
        int index = GetValidLevelIndex(levelIndex);
        return index < UnlockedLevelCount;
    }

    public int GetLevelRotateMax(int levelIndex)
    {
        if (LevelCount == 0)
        {
            return Mathf.Max(0, fallbackRotateMax);
        }

        int index = GetValidLevelIndex(levelIndex);
        if (levelDatabase != null)
        {
            return levelDatabase.GetLevelRotateMax(index);
        }

        return Mathf.Max(0, fallbackRotateMax);
    }

    public void SetCurrentLevelIndex(int levelIndex)
    {
        if (LevelCount == 0)
        {
            return;
        }

        int index = GetValidLevelIndex(levelIndex);
        int unlockedMaxIndex = Mathf.Max(0, UnlockedLevelCount - 1);
        index = Mathf.Min(index, unlockedMaxIndex);

        PlayerPrefs.SetInt(CurrentLevelKey, index);
        PlayerPrefs.Save();
    }

    public void UnlockLevel(int levelIndex)
    {
        if (LevelCount == 0)
        {
            return;
        }

        int targetCount = Mathf.Clamp(levelIndex + 1, 1, LevelCount);
        if (targetCount <= UnlockedLevelCount)
        {
            return;
        }

        PlayerPrefs.SetInt(UnlockedLevelKey, targetCount);
        PlayerPrefs.Save();
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(UnlockedLevelKey);
        PlayerPrefs.DeleteKey(CurrentLevelKey);
        PlayerPrefs.Save();
    }

    int GetValidLevelIndex(int index)
    {
        if (LevelCount <= 0)
        {
            return 0;
        }

        return Mathf.Clamp(index, 0, LevelCount - 1);
    }
}
