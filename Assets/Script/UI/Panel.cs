using UnityEngine;

public class Panel : UIPanel
{
    [SerializeField] private string panelId;
    public bool Active = false;
    public string PanelId
    {
        get
        {
            if (string.IsNullOrEmpty(panelId))
            {
                return gameObject.name;
            }

            return panelId;
        }
    }

    public override void Show()
    {
        base.Show();
        Active = true;
    }

    public override void Hide()
    {
        base.Hide();
        Active = false;
    }
}
