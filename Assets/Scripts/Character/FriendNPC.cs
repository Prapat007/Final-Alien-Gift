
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

        EquipmentSO item = player.CurrentItem;

        if (item == null)
        {
            Debug.Log("ยังไม่ได้ถือของขวัญ");
            return;
        }

        // ตรวจว่าไอเทมส่งให้ NPC คนนี้หรือไม่
        if (item.targetFriendID == friendID)
        {
            string deliveredItemName = item.itemName;

            // เพิ่ม EXP
            GameManger.Instance.GainExperience(item.rewardExp);

            // ลบของจาก Inventory และมือ
            player.RemoveItem();

            // ทำเครื่องหมาย NPC ว่าส่งของแล้ว
            isCompleted = true;

            // แจ้ง QuestManager
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.ReportCorrectDelivery();
            }

            Debug.Log(
                "ส่ง " + deliveredItemName +
                " ให้ " + npcName + " สำเร็จ!"
            );
        }
        else
        {
            // ส่งผิด NPC
            GameManger.Instance.LoseExperience(wrongExp);

            // ลบไอเทมตามระบบเดิมของเกม
            player.RemoveItem();

            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.ReportWrongDelivery();
            }

            Debug.Log("ส่งของผิดคน!");
        }
    }
}
