
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [System.Serializable]
    public class QuestObjective
    {
        public string npcID;
        public string npcName;
        public string itemName;

        [HideInInspector]
        public bool completed;
    }

    [Header("Quest Objectives")]
    [SerializeField]
    private List<QuestObjective> objectives =
        new List<QuestObjective>();

    [Header("Quest UI")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private TMP_Text questText;

    [Header("Result UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    [Header("Star Images")]
    [SerializeField] private Image[] starImages;
    [SerializeField] private Sprite filledStar;
    [SerializeField] private Sprite emptyStar;

    private int wrongDeliveryCount;
    private bool questFinished;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (questPanel != null)
            questPanel.SetActive(true);

        if (resultPanel != null)
            resultPanel.SetActive(false);

        UpdateQuestUI();
        UpdateStarImages(0);
    }

    // ส่งของถูกต้อง
    public bool ReportCorrectDelivery(
        string npcID,
        string itemName)
    {
        if (questFinished)
            return false;

        foreach (QuestObjective objective in objectives)
        {
            if (objective == null)
                continue;

            if (objective.completed)
                continue;

            // ตรวจ NPC และไอเทม
            if (objective.npcID == npcID &&
                objective.itemName == itemName)
            {
                objective.completed = true;

                Debug.Log(
                    "Quest Complete: " +
                    itemName + " -> " +
                    objective.npcName
                );

                UpdateQuestUI();
                CheckQuestComplete();

                return true;
            }
        }

        Debug.Log(
            "ไม่พบ Quest Objective: " +
            npcID + " / " + itemName
        );

        return false;
    }

    // ส่งของผิด
    public void ReportWrongDelivery()
    {
        if (questFinished)
            return;

        wrongDeliveryCount++;

        Debug.Log(
            "Wrong Delivery: " +
            wrongDeliveryCount
        );
    }

    // อัปเดตรายการเควส
    private void UpdateQuestUI()
    {
        if (questText == null)
            return;

        questText.text = "QUEST: DELIVER GIFTS\n\n";

        foreach (QuestObjective objective in objectives)
        {
            if (objective == null)
                continue;

            string status = objective.completed
                ? "[DONE]"
                : "[ ]";

            questText.text +=
                status + " " +
                objective.itemName +
                " -> " +
                objective.npcName +
                "\n";
        }
    }

    // ตรวจว่าเควสครบหรือยัง
    private void CheckQuestComplete()
    {
        if (questFinished)
            return;

        if (objectives.Count == 0)
            return;

        foreach (QuestObjective objective in objectives)
        {
            if (objective == null)
                return;

            if (!objective.completed)
                return;
        }

        questFinished = true;

        int stars = CalculateStars();

        if (questPanel != null)
            questPanel.SetActive(false);

        if (resultPanel != null)
            resultPanel.SetActive(true);

        if (resultText != null)
            resultText.text = "QUEST COMPLETE!";

        UpdateStarImages(stars);

        Debug.Log(
            "Quest Finished! Stars: " +
            stars
        );
    }

    // คำนวณดาว
    private int CalculateStars()
    {
        if (wrongDeliveryCount == 0)
            return 3;

        if (wrongDeliveryCount <= 2)
            return 2;

        return 1;
    }

    // เปลี่ยนรูปดาว
    private void UpdateStarImages(int stars)
    {
        if (starImages == null)
            return;

        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] == null)
                continue;

            if (i < stars)
            {
                starImages[i].sprite = filledStar;
            }
            else
            {
                starImages[i].sprite = emptyStar;
            }
        }
    }
}
