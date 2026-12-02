using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private Image[] slotIcons;


    public static UIManager Instance { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Start()
    {


        if (inventory == null)
        {
            Debug.LogError("UIManager: ยังไม่ได้ Assign Inventory!");
            return;
        }

        inventory.OnInventoryChanged += UpdateInventory;
        UpdateInventory();
    }

    public void UpdateInventory()
    {
        if (inventory == null) return;

        for (int i = 0; i < slotIcons.Length; i++)
        {
            if (slotIcons[i] == null) continue;

            EquipmentSO gift = inventory.Gift[i];
            ToolSO tool = inventory.Tools[i];

            if (gift != null)
            {
                slotIcons[i].sprite = gift.icon;
                slotIcons[i].enabled = true;
            }
            else if (tool != null)
            {
                slotIcons[i].sprite = tool.icon;
                slotIcons[i].enabled = true;
            }
            else
            {
                slotIcons[i].sprite = null;
                slotIcons[i].enabled = false;
            }
        }
    }
   
}
