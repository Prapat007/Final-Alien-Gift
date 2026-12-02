using UnityEngine;

public abstract class ItemSO : ScriptableObject
{
    [Header("Item Information")]
    public string itemID;
    public string itemName;

    [TextArea(3, 5)]
    public string description;

    [Header("Visual")]
    public Sprite icon;
    public GameObject itemPrefab;

    public abstract void ApplyEffect(Player player);
}