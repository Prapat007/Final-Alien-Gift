
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;

    [Header("Quest Settings")]
    [SerializeField] private int requiredDeliveries = 3;
    [SerializeField] private string nextSceneName = "NextScene";

    private int completedDeliveries;
    private bool questFinished;

    public int CompletedDeliveries => completedDeliveries;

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

        Debug.Log("ส่งของสำเร็จ: " + completedDeliveries +
                  " / " + requiredDeliveries);

        if (completedDeliveries >= requiredDeliveries)
        {
            questFinished = true;

            Debug.Log("ส่งของครบแล้ว! เปลี่ยน Scene");

            SceneManager.LoadScene(nextSceneName);
        }
    }
}
