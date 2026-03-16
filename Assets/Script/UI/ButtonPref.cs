using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonPref : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] private Sprite unlockSpr;
    [SerializeField] private Sprite lockSpr;
    [SerializeField] private Sprite currentLvSpr;
    [SerializeField] private Sprite playedLvSpr;

    [Header("UI")]
    [SerializeField] private Image lvImg;
    [SerializeField] private Image currentLvImg;
    [SerializeField] private TMP_Text levelTxt;
    [SerializeField] private Button button;

    public void Setup(int levelIndex, int highestUnlockedLevelIndex, UnityAction onClick)
    {
        if (button == null)
        {
            button = GetComponent<Button>();
        }

        if (levelTxt != null)
        {
            levelTxt.text = (levelIndex + 1).ToString();
        }

        bool isLocked = levelIndex > highestUnlockedLevelIndex;
        bool isCurrentLevel = levelIndex == highestUnlockedLevelIndex;
        bool isPlayedLevel = levelIndex < highestUnlockedLevelIndex;

        if (lvImg != null)
        {
            if (isLocked)
            {
                lvImg.sprite = lockSpr;
            }
            else if (isPlayedLevel)
            {
                lvImg.sprite = unlockSpr;
                currentLvImg.sprite = playedLvSpr;
            }
            else
            {
                lvImg.sprite = unlockSpr;
                currentLvImg.sprite = currentLvSpr;
            }
        }


        currentLvImg.gameObject.SetActive(!isLocked);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(onClick);
        button.interactable = !isLocked;
    }
}
