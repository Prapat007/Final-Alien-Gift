
using UnityEngine;

public class WaterTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.SetNearWater(true);
            Debug.Log("Player เข้าใกล้น้ำแล้ว");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponent<Player>();

        if (player != null)
        {
            player.SetNearWater(false);
            Debug.Log("Player ออกจากน้ำแล้ว");
        }
    }
}
