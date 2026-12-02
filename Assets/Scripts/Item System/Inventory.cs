using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [Header("Inventory Settings")]
    [SerializeField] private int maxSlots = 5;
    public int allInventory;

    [Header("Collected Items")]
    [SerializeField] private List<EquipmentSO> gift = new List<EquipmentSO>();
    [SerializeField] private List<ToolSO> tool = new List<ToolSO>();

    public event Action OnInventoryChanged;
    public IReadOnlyList<EquipmentSO> Gift => gift;
    public IReadOnlyList<ToolSO> Tools => tool;

    private void Awake()
    {
        while (gift.Count < maxSlots)
        {
            gift.Add(null);
        }
        while (tool.Count < maxSlots)
        {
            tool.Add(null);
        }
    }
    private int FindEmptySlot()
    {
        for (int i = 0; i < maxSlots; i++)
        {
            if (gift[i] == null && tool[i] == null) return i;
        }
        return -1;
    }

    //[Header("Gift")]
    public bool AddItem(EquipmentSO item)
    {
        if (item == null)
        {
            Debug.LogWarning("Item is null!");
            return false;
        }
        int slot = FindEmptySlot();

        if (slot == -1)
        {
            Debug.Log("Inventory is Full!");
            return false;
        }

        gift[slot] = item;
        allInventory++;
        OnInventoryChanged?.Invoke();

        Debug.Log("Collected: " + item.itemName);
        Debug.Log("Inventory: " + allInventory + "/" + maxSlots);

        return true;
    }

    public bool RemoveItem(EquipmentSO item)
    {
        int index = gift.IndexOf(item);
        if (index == -1) return false;
        gift[index] = null;
        allInventory--;
        OnInventoryChanged?.Invoke();
        Debug.Log($"Remove : {item.itemName}");
        return true;
    }

    public bool HasItem(EquipmentSO item)
    {
        return gift.Contains(item);
    }

    public int GetItemCount()
    {
        return allInventory;
    }

    // Item

    public bool AddTool(ToolSO item)
    {
        if (item == null) return false;

        // ป้องกันการเก็บ Tool ชิ้นเดิมซ้ำ
        if (tool.Contains(item))
        {
            Debug.Log("You already have this Tool!");
            return false;
        }

        int slot = FindEmptySlot();

        if (slot == -1)
        {
            Debug.Log("Inventory is full!");
            return false;
        }

        tool[slot] = item;
        allInventory++;

        OnInventoryChanged?.Invoke();

        Debug.Log("Collected Tool: " + item.itemName);
        return true;
    }

    public bool RemoveTool(ToolSO item)
    {
        int index = tool.IndexOf(item);
        if (index == -1) return false;
        tool[index] = null;
        allInventory--;
        OnInventoryChanged?.Invoke();
        Debug.Log($"Removed : {item.itemName}");

        return true;
    }

    public bool HasTool(ToolSO item)
    {
        return tool.Contains(item);
    }

    public int GetToolCount()
    {
        return tool.FindAll(item => item != null).Count;
    }
}