using UnityEngine;
using UnityEngine.UI;

public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Text levelText;
    [SerializeField] private GameObject lockObject;

    public void Setup(int levelIndex, bool unlocked, System.Action<int> onClick)
    {
        if (levelText != null)
        {
            levelText.text = (levelIndex + 1).ToString();
        }

        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => onClick?.Invoke(levelIndex));
            button.interactable = unlocked;
        }

        if (lockObject != null)
        {
            lockObject.SetActive(!unlocked);
        }
    }
}
