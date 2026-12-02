using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;

    private void Start()
    {
        if (player != null)
            offset = transform.position - player.transform.position;
    }

    private void LateUpdate()
    {
        // After a loss, the player is destroyed; leave the camera in place.
        if (player != null)
            transform.position = player.transform.position + offset;
    }
}