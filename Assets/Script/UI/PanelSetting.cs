using UnityEngine;
using UnityEngine.UI;

public class PanelSetting : Panel
{
    [SerializeField] private Button btnHome;
    [SerializeField] private Button btnReplay;
    [SerializeField] private Button btnPlay;

    protected override void Awake()
    {
        base.Awake();

        btnHome.onClick.AddListener(OnClickHome);
        btnReplay.onClick.AddListener(OnClickReplay);
        btnPlay.onClick.AddListener(OnClickPlay);
    }

    protected override void OnDestroy()
    {
        btnHome.onClick.RemoveListener(OnClickHome);
        btnReplay.onClick.RemoveListener(OnClickReplay);
        btnPlay.onClick.RemoveListener(OnClickPlay);

        base.OnDestroy();
    }

    private void OnClickHome()
    {
        HUDSystem.Instance?.Show<PanelHome>(hideOthers: true);
        Hide();
    }

    private void OnClickReplay()
    {
        GameManager.Instance?.RestartLevel();
        Hide();
    }

    private void OnClickPlay()
    {
        GameManager.Instance.ActiveGrid.gameObject.SetActive(true);
        Hide();
    }
}
