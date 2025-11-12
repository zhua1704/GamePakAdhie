using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public BoxCollider2D trigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (RespawnController.Instance != null)
            {
                RespawnController.Instance.respawnX = transform.position.x;
                RespawnController.Instance.respawnY = transform.position.y;
                RespawnController.Instance.respawnZ = transform.position.z;
                trigger.enabled = false;
            }
        }
    }
}
 