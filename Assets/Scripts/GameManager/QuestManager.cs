
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("NPC Quest List")]
    [SerializeField] private List<FriendNPC> npcList = new List<FriendNPC>();

    [Header("Quest UI")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private TMP_Text questText;

    [Header("Result UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text starText;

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
    }

    public void ReportCorrectDelivery()
    {
        UpdateQuestUI();
        CheckQuestComplete();
    }

    public void ReportWrongDelivery()
    {
        wrongDeliveryCount++;
        UpdateQuestUI();
    }

    private void UpdateQuestUI()
    {
        if (questText == null)
            return;

        questText.text = "QUEST: DELIVER GIFTS\n\n";

        foreach (FriendNPC npc in npcList)
        {
            if (npc == null)
                continue;

            string status = npc.IsCompleted ? "[DONE]" : "[ ]";

            string itemName = "Unknown Item";

            if (npc.RequiredItem != null)
                itemName = npc.RequiredItem.itemName;

            questText.text +=
                status + " " +
                itemName + " -> " +
                npc.NPCName + "\n";
        }
    }

    private void CheckQuestComplete()
    {
        if (questFinished)
            return;

        if (npcList.Count == 0)
            return;

        foreach (FriendNPC npc in npcList)
        {
            if (npc == null || !npc.IsCompleted)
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

        if (starText != null)
            starText.text = GetStarsText(stars);

        Debug.Log("Quest Complete! Stars: " + stars);
    }

    private int CalculateStars()
    {
        if (wrongDeliveryCount == 0)
            return 3;

        if (wrongDeliveryCount <= 2)
            return 2;

        return 1;
    }

    private string GetStarsText(int stars)
    {
        string result = "";

        for (int i = 0; i < 3; i++)
        {
            if (i < stars)
                result += "★ ";
            else
                result += "☆ ";
        }

        return result;
    }
}
