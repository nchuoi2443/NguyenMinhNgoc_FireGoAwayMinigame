using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatabase", menuName = "FireGoAway/Level Database")]
public class LevelDatabaseSO : ScriptableObject
{
    [SerializeField] private List<GridManager> levelPrefabs = new();
    [SerializeField] private List<int> levelRotateMax = new();
    [SerializeField] private int defaultLevelRotateMax = 20;
    [SerializeField] private int defaultUnlockedLevelCount = 1;

    public int LevelCount => levelPrefabs != null ? levelPrefabs.Count : 0;
    public int DefaultUnlockedLevelCount => defaultUnlockedLevelCount;

    public GridManager GetLevelPrefab(int index)
    {
        if (levelPrefabs == null || levelPrefabs.Count == 0)
        {
            return null;
        }

        index = Mathf.Clamp(index, 0, levelPrefabs.Count - 1);
        return levelPrefabs[index];
    }

    public int GetLevelRotateMax(int index)
    {
        if (levelPrefabs == null || levelPrefabs.Count == 0)
        {
            return Mathf.Max(0, defaultLevelRotateMax);
        }

        int clampedIndex = Mathf.Clamp(index, 0, levelPrefabs.Count - 1);
        if (levelRotateMax == null || clampedIndex >= levelRotateMax.Count)
        {
            return Mathf.Max(0, defaultLevelRotateMax);
        }

        return Mathf.Max(0, levelRotateMax[clampedIndex]);
    }
}
