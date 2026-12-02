
using UnityEngine;

public class FriendNPC : Identity, IInteractable
{
    [Header("NPC Quest Information")]
    [SerializeField] private string friendID;
    [SerializeField] private string npcName;
    [SerializeField] private EquipmentSO requiredItem;

    [Header("Experience")]
    [SerializeField] private int wrongExp = 20;

    private bool isCompleted;

    public string FriendID => friendID;
    public string NPCName => npcName;
    public EquipmentSO RequiredItem => requiredItem;
    public bool IsCompleted => isCompleted;

    public void Use(Player player)
    {
        if (isCompleted || player == null)
            return;

        // ถ้ากำลังถือ Tool อยู่ ไม่ให้ส่งของ
        if (player.EquippedTool != null)
        {
            Debug.Log("เก็บ Tool ก่อนส่งของ");
            return;
        }

        // ตรวจสอบไอเทมที่กำลังถือ
        EquipmentSO item = player.CurrentItem;

        if (item == null)
        {
            Debug.Log("ยังไม่ได้ถือของขวัญ");
            return;
        }

        // ตรวจสอบว่าตั้งค่าไอเทมที่ NPC ต้องการหรือยัง
        if (requiredItem == null)
        {
            Debug.LogWarning(
                "ยังไม่ได้ตั้ง Required Item ของ NPC: " + npcName
            );
            return;
        }

        // ตรวจว่าไอเทมตรงกับ NPC คนนี้หรือไม่
        bool isCorrectItem =
            item == requiredItem &&
            item.targetFriendID == friendID;

        if (isCorrectItem)
        {
            // ตรวจว่า QuestManager มีอยู่หรือไม่
            if (QuestManager.Instance == null)
            {
                Debug.LogWarning("ไม่พบ QuestManager");
                return;
            }

            // แจ้ง QuestManager พร้อมส่ง NPC ID และชื่อไอเทม
            bool questAccepted =
                QuestManager.Instance.ReportCorrectDelivery(
                    friendID,
                    item.itemName
                );

            // ถ้าไม่ตรงกับรายการเควส จะไม่ลบของ
            if (!questAccepted)
            {
                Debug.LogWarning(
                    "ไอเทมไม่ตรงกับ Quest Objective ของ " + npcName
                );
                return;
            }

            // เพิ่ม EXP
            GameManger.Instance.GainExperience(item.rewardExp);

            // ลบของจาก Inventory และมือ
            player.RemoveItem();

            // ทำเครื่องหมายว่าส่งของสำเร็จแล้ว
            isCompleted = true;

            Debug.Log(
                "ส่ง " + item.itemName +
                " ให้ " + npcName + " สำเร็จ!"
            );
        }
        else
        {
            // ส่งของผิด NPC หรือผิดไอเทม
            GameManger.Instance.LoseExperience(wrongExp);

            // ลบไอเทมตามระบบเดิม
            player.RemoveItem();

            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.ReportWrongDelivery();
            }

            Debug.Log("ส่งของผิดคนหรือผิดไอเทม!");
        }
    }
}
