using UnityEngine;
public enum EquipSlot
{
    Flower,
    Fish,
    Posion,
    Shovel,
    Gift

}

[CreateAssetMenu(fileName = "NewEquipment", menuName = "Item System/Gift Item")]
public class EquipmentSO : ItemSO
{
    [Header("Delivery Target")]
    public string targetFriendID;
    public int rewardExp;

    public EquipSlot slot;

    public override void ApplyEffect(Player player)
    {
        if (player == null) return;

        bool added = player.CollectGift(this);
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
