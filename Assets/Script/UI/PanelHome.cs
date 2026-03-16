using UnityEngine;
using UnityEngine.UI;

public class PanelHome : Panel
{
    [SerializeField] private Button btnPlay;

    protected override void Awake()
    {
        base.Awake();

        if (btnPlay != null)
        {
            btnPlay.onClick.AddListener(OnClickPlay);
        }
    }

    protected override void OnDestroy()
    {
        if (btnPlay != null)
        {
            btnPlay.onClick.RemoveListener(OnClickPlay);
        }

        base.OnDestroy();
    }

    private void OnClickPlay()
    {
        if (HUDSystem.Instance != null)
        {
            HUDSystem.Instance.Show<PanelLevelSelect>(hideOthers: true);
            //GameManager.Instance?.StartLevelFromMenu(GameManager.Instance.CurrentLevelIndex);
            return;
        }

    }
}
