using UnityEngine;

public enum ToolSlot
{
    FishingRod,
    Shovel
}

[CreateAssetMenu(fileName = "NewTool", menuName = "Item System / Tool")]
public class ToolSO : ItemSO
{
    public ToolSlot slot;
    public override void ApplyEffect(Player player)
    {
        if (player == null) return;

        bool added = player.CollectItem(this);
        if (added)
        {
            Debug.Log($"{player.IdentityName} collected {itemName}.");
        }
        else
        {
            Debug.Log("Inventory Full");
        }

    }
}
