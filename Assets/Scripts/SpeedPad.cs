using UnityEngine;

public class SpeedPad : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
            player.ActivateSpeedBoost(2f, 5f);
    }
}
