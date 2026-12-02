
using UnityEngine;

public class DiggableSpot : MonoBehaviour
{
    [Header("Dig Reward")]
    [SerializeField] private EquipmentSO reward;

    private bool isDug;

    public bool IsDug => isDug;
    public EquipmentSO Reward => reward;

    public void MarkDug()
    {
        isDug = true;
        Debug.Log("Digging spot has been dug!");
    }
}
