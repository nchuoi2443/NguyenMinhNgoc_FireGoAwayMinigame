using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelLevelSelect : Panel
{
    [SerializeField] private Transform buttonRoot;
    [SerializeField] private ButtonPref levelButtonPrefab;
    [SerializeField] private Button btnHome;

    private readonly List<ButtonPref> spawnedButtons = new();

    private void OnEnable()
    {
        BuildLevelButtons();
        btnHome.onClick.AddListener(OnClickHome);

    }

    private void OnDisable()
    {
        btnHome.onClick.RemoveListener(OnClickHome);
        ClearButtons();
    }

    private void OnClickHome()
    {
        HUDSystem.Instance.Show<PanelHome>(hideOthers: true);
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

    private void HandleClickLevel(int levelIndex)
    {
        GameManager.Instance?.StartLevelFromMenu(levelIndex);
    }

    private void ClearButtons()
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
