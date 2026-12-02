
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EXPUI : MonoBehaviour
{
    [Header("EXP UI")]
    [SerializeField] private Slider expSlider;
    [SerializeField] private TMP_Text expText;
    [SerializeField] private TMP_Text levelText;

    private bool isSubscribed;

    private void Start()
    {
        SubscribeEXP();
    }

    private void OnEnable()
    {
        SubscribeEXP();
    }

    private void OnDisable()
    {
        UnsubscribeEXP();
    }

    private void SubscribeEXP()
    {
        if (isSubscribed)
            return;

        if (GameManger.Instance == null)
        {
            Debug.LogWarning("GameManger Instance is NULL!");
            return;
        }

        GameManger.Instance.OnExpChanged += UpdateEXP;
        GameManger.Instance.OnLevelChanged += UpdateLevel;

        isSubscribed = true;

        UpdateEXP(GameManger.Instance.CurrentEXP);
        UpdateLevel(GameManger.Instance.Level);

        Debug.Log("EXP UI Connected!");
    }

    private void UnsubscribeEXP()
    {
        if (!isSubscribed)
            return;

        if (GameManger.Instance != null)
        {
            GameManger.Instance.OnExpChanged -= UpdateEXP;
            GameManger.Instance.OnLevelChanged -= UpdateLevel;
        }

        isSubscribed = false;
    }


    private void UpdateEXP(int exp)
    {
        if (GameManger.Instance == null)
            return;

        int maxEXP = GameManger.Instance.EXPToNextLevel;

        if (expSlider != null)
        {
            expSlider.minValue = 0;
            expSlider.maxValue = maxEXP;
            expSlider.value = exp;

            Debug.Log($"Slider Updated: {exp} / {maxEXP}");
        }
        else
        {
            Debug.LogWarning("EXP Slider is not assigned!");
        }

        if (expText != null)
        {
            expText.text = exp + " / " + maxEXP + " EXP";
        }
    }


    private void UpdateLevel(int level)
    {
        if (levelText != null)
        {
            levelText.text = "LV. " + level;
        }
    }
}
