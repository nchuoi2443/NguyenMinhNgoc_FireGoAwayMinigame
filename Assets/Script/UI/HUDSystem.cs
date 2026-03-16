using System.Collections.Generic;
using UnityEngine;

public class HUDSystem : MonoBehaviour
{
    public static HUDSystem Instance { get; private set; }

    [Header("Panel Setup")]
    [SerializeField] private Transform panelRoot;
    [SerializeField] private List<Panel> panelPrefabs = new();
    [SerializeField] private Panel firstPanelActive;

    private readonly List<Panel> spawnedPanels = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (firstPanelActive == null)
        {
            return;
        }

        Panel panel = SpawnPanel(firstPanelActive);
        if (panel == null)
        {
            return;
        }

        HideAllExcept(panel);
        panel.Show();
    }

    public TPanel SpawnPanel<TPanel>() where TPanel : Panel
    {
        TPanel prefab = FindPanelPrefab<TPanel>();
        if (prefab == null)
        {
            return null;
        }

        return SpawnPanel(prefab) as TPanel;
    }

    public TPanel Show<TPanel>(bool hideOthers = false, bool asPopUp = false) where TPanel : Panel
    {
        TPanel activePanel = FindActivePanel<TPanel>();
        if (activePanel == null)
        {
            activePanel = SpawnPanel<TPanel>();
        }

        if (activePanel == null)
        {
            return null;
        }

        if (hideOthers)
        {
            HideAllExcept(activePanel);
        }

        if (asPopUp)
        {
            activePanel.PopUp();
        }
        else
        {
            activePanel.Show();
        }

        return activePanel;
    }

    public void Hide<TPanel>() where TPanel : Panel
    {
        TPanel activePanel = FindActivePanel<TPanel>();
        if (activePanel == null)
        {
            return;
        }

        activePanel.Hide();
    }

    public void HideAll()
    {
        foreach (var panel in spawnedPanels)
        {
            if (panel == null)
            {
                continue;
            }

            panel.Hide();
        }
    }

    public void HideAllExcept<TPanel>() where TPanel : Panel
    {
        TPanel exceptPanel = FindActivePanel<TPanel>();
        HideAllExcept(exceptPanel);
    }

    public TPanel FindActivePanel<TPanel>() where TPanel : Panel
    {
        foreach (var spawned in spawnedPanels)
        {
            if (spawned is TPanel typedPanel)
            {
                return typedPanel;
            }
        }

        return null;
    }

    private Panel SpawnPanel(Panel panelPrefab)
    {
        if (panelPrefab == null)
        {
            return null;
        }

        Panel activePanel = FindActivePanel(panelPrefab);
        if (activePanel != null)
        {
            return activePanel;
        }

        Transform root = panelRoot != null ? panelRoot : transform;
        Panel panelInstance = Instantiate(panelPrefab, root, false);
        panelInstance.gameObject.name = panelPrefab.gameObject.name;
        FitToScreen(panelInstance);
        panelInstance.Hide();

        RegisterPanel(panelInstance);
        return panelInstance;
    }

    private Panel FindActivePanel(Panel panelPrefab)
    {
        if (panelPrefab == null)
        {
            return null;
        }

        System.Type targetType = panelPrefab.GetType();
        foreach (var spawned in spawnedPanels)
        {
            if (spawned == null)
            {
                continue;
            }

            if (spawned.GetType() == targetType)
            {
                return spawned;
            }
        }

        return null;
    }

    private void HideAllExcept(Panel exceptPanel)
    {
        foreach (var panel in spawnedPanels)
        {
            if (panel == null || panel == exceptPanel)
            {
                continue;
            }

            panel.Hide();
        }
    }

    private void FitToScreen(Panel panel)
    {
        if (panel == null)
        {
            return;
        }

        RectTransform panelRect = panel.transform as RectTransform;
        if (panelRect == null)
        {
            return;
        }

        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.anchoredPosition = Vector2.zero;
        panelRect.sizeDelta = Vector2.zero;
        panelRect.localScale = Vector3.one;
    }

    private TPanel FindPanelPrefab<TPanel>() where TPanel : Panel
    {
        foreach (var prefab in panelPrefabs)
        {
            if (prefab is TPanel typedPrefab)
            {
                return typedPrefab;
            }
        }

        return null;
    }

    private void RegisterPanel(Panel panel)
    {
        if (panel == null)
        {
            return;
        }

        if (!spawnedPanels.Contains(panel))
        {
            spawnedPanels.Add(panel);
        }
    }
}
