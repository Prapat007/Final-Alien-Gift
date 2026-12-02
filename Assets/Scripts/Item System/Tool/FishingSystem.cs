using System.Collections;
using UnityEngine;
using TMPro;

public class FishingSystem : MonoBehaviour
{
    [Header("Fishing UI")]
    [SerializeField] private GameObject fishingPanel;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text clickText;

    [Header("Fishing Settings")]
    [SerializeField] private float minWaitTime = 1f;
    [SerializeField] private float maxWaitTime = 3f;
    [SerializeField] private int requiredClicks = 10;

    [Header("Fish Rewards")]
    [SerializeField] private EquipmentSO[] fishRewards;

    private bool isFishing;
    private bool fishBite;
    private int currentClicks;

    private Player currentPlayer;

    private void Start()
    {
        if (fishingPanel != null)
            fishingPanel.SetActive(false);
    }

    private void Update()
    {
        if (!isFishing || !fishBite)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            currentClicks++;

            if (clickText != null)
                clickText.text = currentClicks + " / " + requiredClicks;

            if (currentClicks >= requiredClicks)
            {
                StartCoroutine(FinishFishing());
            }
        }
    }

    public void StartFishing(Player player)
    {
        if (isFishing || player == null)
            return;

        if (fishRewards == null || fishRewards.Length == 0)
        {
            Debug.LogWarning("ยังไม่ได้ใส่ Fish Rewards!");
            return;
        }

        currentPlayer = player;
        isFishing = true;
        fishBite = false;
        currentClicks = 0;

        if (fishingPanel != null)
            fishingPanel.SetActive(true);

        StartCoroutine(WaitForFish());
    }

    private IEnumerator WaitForFish()
    {
        if (statusText != null)
            statusText.text = "Waiting for fish...";

        if (clickText != null)
            clickText.text = "";

        float waitTime = Random.Range(minWaitTime, maxWaitTime);

        yield return new WaitForSeconds(waitTime);

        fishBite = true;

        if (statusText != null)
            statusText.text = "A fish is biting! Click quickly!";

        if (clickText != null)
            clickText.text = "0 / " + requiredClicks;
    }

    private IEnumerator FinishFishing()
    {
        fishBite = false;

        if (statusText != null)
            statusText.text = "You caught a fish!";

        EquipmentSO fish = fishRewards[
            Random.Range(0, fishRewards.Length)
        ];

        if (fish != null && currentPlayer != null)
        {
            bool added = currentPlayer.CollectGift(fish);

            if (added)
            {
                Debug.Log("Caught: " + fish.itemName);
            }
            else
            {
                if (statusText != null)
                    statusText.text = "Inventory is full!";
            }
        }

        yield return new WaitForSeconds(1.5f);

        if (fishingPanel != null)
            fishingPanel.SetActive(false);

        currentPlayer = null;
        isFishing = false;
    }
}