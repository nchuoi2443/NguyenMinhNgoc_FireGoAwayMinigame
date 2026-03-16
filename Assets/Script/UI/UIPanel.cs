using UnityEngine;
using UnityEngine.UI;

public class UIPanel : MonoBehaviour 
{
    [Header("Common")]
    [SerializeField] private bool hideOnAwake = true;
    [SerializeField] private Button closeBtn;
    [SerializeField] private CanvasGroup canvasGroup;

    public bool IsVisible { get; private set; }

    protected virtual void Awake()
    {
        if (canvasGroup == null)
        {
            TryGetComponent(out canvasGroup);
        }

        if (closeBtn != null)
        {
            closeBtn.onClick.AddListener(CloseBtn);
        }

        if (hideOnAwake)
        {
            Hide();
            return;
        }

        Show();
    }

    protected virtual void OnDestroy()
    {
        if (closeBtn != null)
        {
            closeBtn.onClick.RemoveListener(CloseBtn);
        }
    }

    public virtual void Show()
    {
        gameObject.SetActive(true);

        if (canvasGroup != null)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        IsVisible = true;
    }

    public virtual void Hide()
    {
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }

        IsVisible = false;
        gameObject.SetActive(false);
    }

    public virtual void PopUp()
    {
        Show();
        transform.SetAsLastSibling();
    }

    public virtual void CloseBtn()
    {
        Hide();
    }
}
