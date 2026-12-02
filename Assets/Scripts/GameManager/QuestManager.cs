
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("Quest Settings")]
    [SerializeField] private int requiredDeliveries = 3;
    [SerializeField] private string nextSceneName = "EndingScene";

    private int completedDeliveries;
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

    public void ReportCorrectDelivery()
    {
        if (questFinished)
            return;

        completedDeliveries++;

        Debug.Log("ส่งถูก: " + completedDeliveries +
                  " / " + requiredDeliveries);

        if (completedDeliveries >= requiredDeliveries)
        {
            FinishQuest();
        }
    }

    public void ReportWrongDelivery()
    {
        if (questFinished)
            return;

        wrongDeliveryCount++;

        Debug.Log("ส่งผิดทั้งหมด: " + wrongDeliveryCount);
    }

    private void FinishQuest()
    {
        questFinished = true;

        // คำนวณดาวจากจำนวนครั้งที่ส่งผิด
        if (wrongDeliveryCount == 0)
        {
            QuestResult.stars = 3;
        }
        else if (wrongDeliveryCount <= 2)
        {
            QuestResult.stars = 2;
        }
        else
        {
            QuestResult.stars = 1;
        }

        Debug.Log("ได้รับดาว: " + QuestResult.stars);

        SceneManager.LoadScene(nextSceneName);
    }
}
