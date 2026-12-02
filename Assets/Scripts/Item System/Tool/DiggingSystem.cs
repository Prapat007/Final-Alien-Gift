
using System.Collections;
using UnityEngine;

public class DiggingSystem : MonoBehaviour
{
    [Header("Digging")]
    [SerializeField] private float diggingTime = 2f;

    private bool isDigging;

    public void StartDigging(Player player, Collider hit)
    {
        if (isDigging)
            return;

        if (player == null || hit == null)
            return;

        DiggableSpot spot = hit.GetComponentInParent<DiggableSpot>();

        if (spot == null)
        {
            Debug.Log("จุดนี้ไม่สามารถขุดได้!");
            return;
        }

        if (spot.IsDug)
        {
            Debug.Log("จุดนี้ขุดไปแล้ว!");
            return;
        }

        StartCoroutine(DigCoroutine(player, spot));
    }

    private IEnumerator DigCoroutine(Player player, DiggableSpot spot)
    {
        isDigging = true;

        Debug.Log("เริ่มขุด...");

        yield return new WaitForSeconds(diggingTime);

        EquipmentSO reward = spot.Reward;

        if (reward != null)
        {
            bool collected = player.CollectGift(reward);

            if (collected)
            {
                spot.MarkDug();
                Debug.Log("ขุดเจอ: " + reward.itemName);
            }
            else
            {
                Debug.Log("Inventory เต็ม! ลองขุดอีกครั้ง");
            }
        }
        else
        {
            spot.MarkDug();
            Debug.Log("ขุดไม่พบอะไร!");
        }

        isDigging = false;
    }
}
