using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PanelGamePlay : Panel
{
    [SerializeField] private TextMeshProUGUI currentLevelTxt;
    [SerializeField] private Button btnSetting;
    [SerializeField] private TextMeshProUGUI rotationsLeftTxt;

    private int maxRotations;
    private int usedRotations;
    private int leftRotations;

    protected override void Awake()
    {
        base.Awake();

        if (btnSetting != null)
        {
            btnSetting.onClick.AddListener(OnClickSetting);
        }
    }

    private void OnEnable()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.LevelLoaded += HandleLevelLoaded;
        GameEventBus.RuntimeInstance.PipeRotated += HandlePipeRotated;
        GameEventBus.RuntimeInstance.LevelWon += HandleLevelWon;
        GameEventBus.RuntimeInstance.LevelLost += HandleLevelLost;

        HandleLevelLoaded(GameManager.Instance.CurrentLevelIndex);
    }

    private void OnDisable()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        GameManager.Instance.LevelLoaded -= HandleLevelLoaded;

        if (GameEventBus.HasInstance)
        {
            GameEventBus.Instance.PipeRotated -= HandlePipeRotated;
            GameEventBus.Instance.LevelWon -= HandleLevelWon;
            GameEventBus.Instance.LevelLost -= HandleLevelLost;
        }
    }

    protected override void OnDestroy()
    {
        if (btnSetting != null)
        {
            btnSetting.onClick.RemoveListener(OnClickSetting);
        }

        base.OnDestroy();
    }

    private void OnClickSetting()
    {
        HUDSystem.Instance?.Show<PanelSetting>(asPopUp: true);
        GameManager.Instance.ActiveGrid.gameObject.SetActive(false);
    }

    private void HandleLevelLoaded(int levelIndex)
    {
        if (currentLevelTxt != null)
        {
            currentLevelTxt.text = $"Level {levelIndex + 1}";
        }

        int rotateLimit = GameManager.Instance != null ? GameManager.Instance.MaxRotateMoves : 0;
        if (LevelManager.Instance != null)
        {
            rotateLimit = LevelManager.Instance.GetLevelRotateMax(levelIndex);
        }

        maxRotations = Mathf.Max(0, rotateLimit);
        usedRotations = 0;
        leftRotations = maxRotations;

        UpdateRotationLeftText();
        PublishRotationState();
    }

    private void HandlePipeRotated(PipeRotatedEvent payload)
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || manager.IsLevelWon || manager.IsLevelLost || manager.ActiveGrid == null || payload.Cell == null)
        {
            return;
        }

        if (!payload.Cell.transform.IsChildOf(manager.ActiveGrid.transform))
        {
            return;
        }

        if (leftRotations <= 0)
        {
            return;
        }

        usedRotations++;
        leftRotations = Mathf.Max(0, leftRotations - 1);
        UpdateRotationLeftText();
        PublishRotationState();

        if (leftRotations <= 0 && !manager.IsLevelWon)
        {
            manager.MarkLose();
        }
    }

    private void HandleLevelWon(LevelWonEvent payload)
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || payload.Grid == null || manager.ActiveGrid == null)
        {
            return;
        }

        if (payload.Grid != manager.ActiveGrid)
        {
            return;
        }

        StartCoroutine(WaitToDisplayPanel(1f));
    }

    IEnumerator WaitToDisplayPanel (float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        if (GameManager.Instance != null && GameManager.Instance.ActiveGrid != null)
        {
            GameManager.Instance.ActiveGrid.gameObject.SetActive(false);
        }
        HUDSystem.Instance?.Show<PanelWin>(asPopUp: true);
    }

    private void HandleLevelLost(LevelLostEvent payload)
    {
        GameManager manager = GameManager.Instance;
        if (manager == null || manager.ActiveGrid == null || payload.Grid == null)
        {
            return;
        }

        if (payload.Grid != manager.ActiveGrid)
        {
            return;
        }

        StartCoroutine(WaitToDisplayPanelLoss(1f));
    }

    IEnumerator WaitToDisplayPanelLoss(float delayTime)
    {
        yield return new WaitForSeconds(delayTime);
        if (GameManager.Instance != null && GameManager.Instance.ActiveGrid != null)
        {
            GameManager.Instance.ActiveGrid.gameObject.SetActive(false);
        }
        HUDSystem.Instance?.Show<PanelLoss>(asPopUp: true);
    }

    private void UpdateRotationLeftText()
    {
        if (rotationsLeftTxt == null)
        {
            return;
        }

        rotationsLeftTxt.text = $"Rotations Left: {leftRotations}";
    }

    private void PublishRotationState()
    {
        GameEventBus.RuntimeInstance.PublishRotationStateChanged(new RotationStateChangedEvent(usedRotations, leftRotations, maxRotations));
    }
}
