using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FriendNPC : Identity, IInteractable
{
    [SerializeField] private string friendID;

    private bool playerNearby = false;
    private Player nearbyPlayer;

    //    [SerializeField] private int correctExp = 100;
    [SerializeField] private int wrongExp = 20;

    private bool isCompleted;

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            nearbyPlayer = player;
            playerNearby = true;
            Debug.Log("Player come in");
        }
    }
    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponent<Player>();
        if (player != null && player == nearbyPlayer)
        {
            nearbyPlayer = null;
            playerNearby = false;
            Debug.Log("Player come out");

        }

    }
    private void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            Use(nearbyPlayer);
            Debug.Log($"Hold Gift First ");

        }
    }

    public void Use(Player player)
    {
        if (isCompleted || player == null)
            return;

        // ถ้ากำลังถือ Tool ไม่ให้ส่งของให้ NPC
        if (player.EquippedTool != null)
        {
            Debug.Log("Cannot give Tool to NPC!");
            return;
        }

        EquipmentSO Item = player.CurrentItem;

        if (Item == null)
        {
            Debug.Log("Please hold a gift first!");
            return;
        }

        bool correctItem = Item.targetFriendID == CharacterID;


        if (correctItem)
        {
            // เพิ่ม EXP เมื่อส่งของถูกต้อง
            GameManger.Instance.GainExperience(Item.rewardExp);

            // ลบของออกจาก Inventory
            player.RemoveItem();

            // ทำเครื่องหมายว่า NPC คนนี้รับของแล้ว
            isCompleted = true;

            // นับจำนวนการส่งของที่ถูกต้อง
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.ReportCorrectDelivery();
            }

            Debug.Log($"Correct Gift! You get {Item.rewardExp} EXP");
        }

        else
        {
            // ลด EXP เมื่อส่งของผิด
            GameManger.Instance.LoseExperience(wrongExp);
            if (QuestManager.Instance != null)
            {
                QuestManager.Instance.ReportCorrectDelivery();
            }
            // ลบของออกจาก Inventory
            player.RemoveItem();

            Debug.Log($"Wrong Gift! You lose {wrongExp} EXP");
        }
    }


}

