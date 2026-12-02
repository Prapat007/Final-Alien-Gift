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
        if (isCompleted || player == null) return;

        // ถ้ากำลังถือ Tool ไม่ให้ส่งของให้ NPC
        if (player.EquippedTool != null)
        {
            Debug.Log("Cannot give Tool to NPC!");
            return;
        }

        EquipmentSO Item = player.CurrentItem;

        if (Item == null)
        {
            return;
        }

        bool correctItem = Item.targetFriendID == CharacterID;

        if (correctItem)
        {
            GameManger.Instance.GainExperience(Item.rewardExp);
            player.RemoveItem();
            isCompleted = true;
        }
        else
        {
            GameManger.Instance.LoseExperience(wrongExp);
            player.RemoveItem();
        }
    }

}

