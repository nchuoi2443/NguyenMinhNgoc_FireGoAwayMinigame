using System.Collections.Generic;
using UnityEngine;

public class LevelSelectUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Transform buttonRoot;
    [SerializeField] private ButtonPref levelButtonPrefab;

    private readonly List<ButtonPref> spawnedButtons = new();

    void Start()
    {
        BuildLevelButtons();
    }

    public void BuildLevelButtons()
    {
        LevelManager levelManager = LevelManager.Instance;
        if (levelManager == null || levelButtonPrefab == null || buttonRoot == null)
        {
            return;
        }

        ClearButtons();

        int currentLevel = Mathf.Clamp(levelManager.UnlockedLevelCount - 1, 0, Mathf.Max(0, levelManager.LevelCount - 1));

        for (int i = 0; i < levelManager.LevelCount; i++)
        {
            int index = i;
            ButtonPref button = Instantiate(levelButtonPrefab, buttonRoot);
            button.gameObject.SetActive(true);
            button.Setup(index, currentLevel, () => HandleClickLevel(index));
            spawnedButtons.Add(button);
        }
    }

    void HandleClickLevel(int levelIndex)
    {
        if (gameManager == null)
        {
            gameManager = GameManager.Instance;
        }

        if (gameManager == null)
        {
            return;
        }

        gameManager.StartLevelFromMenu(levelIndex);
        HUDSystem.Instance?.Show<PanelGamePlay>(hideOthers: true);
    }

    void ClearButtons()
    {
        for (int i = 0; i < spawnedButtons.Count; i++)
        {
            if (spawnedButtons[i] != null)
            {
                Destroy(spawnedButtons[i].gameObject);
            }
        }

        spawnedButtons.Clear();
    }
}
