
using UnityEngine;
using TMPro;

public class CollectibleItem : MonoBehaviour
{
    [Header("Item Data")]
    [SerializeField] private EquipmentSO itemData;
    [SerializeField] private ToolSO toolData;

    [Header("UI")]
    [SerializeField] private TMP_Text promptText;

    private bool playerNearby;
    private Inventory playerInventory;
    private Player nearbyPlayer;

    private void Start()
    {
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            // ตรวจสอบว่าเป็น Gift หรือ Tool
            if (itemData != null)
            {
                Collect();
            }
            else if (toolData != null)
            {
                CollectTool();
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player == null) return;

        Debug.Log("Player entered!");

        nearbyPlayer = player;
        playerInventory = player.GetComponent<Inventory>();

        if (playerInventory == null)
        {
            Debug.LogWarning("Player ไม่มี Inventory!");
            return;
        }

        playerNearby = true;

        if (promptText != null)
        {
            promptText.gameObject.SetActive(true);
            promptText.text = "Press E to Collect";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();

        if (player == null || player != nearbyPlayer) return;

        playerNearby = false;
        playerInventory = null;
        nearbyPlayer = null;

        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }

    private void Collect()
    {
        if (itemData == null || playerInventory == null)
            return;

        bool added = playerInventory.AddItem(itemData);

        if (added)
        {
            Debug.Log("เก็บ Gift: " + itemData.itemName + " สำเร็จ!");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("ไม่สามารถเก็บ Gift ได้!");
        }
    }

    private void CollectTool()
    {
        if (toolData == null || playerInventory == null)
            return;

        bool added = playerInventory.AddTool(toolData);

        if (added)
        {
            Debug.Log("เก็บ Tool: " + toolData.itemName + " สำเร็จ!");
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("ไม่สามารถเก็บ Tool ได้!");
        }
    }
}
