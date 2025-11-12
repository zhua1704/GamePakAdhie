using UnityEngine;

public class RespawnController : MonoBehaviour
{
    public static RespawnController Instance;

    public float respawnX = 0f; // Manual X position
    public float respawnY = 0f; // Manual Y position
    public float respawnZ = 0f; // Manual Z position

    // Cached respawn position for efficiency
    public Vector3 RespawnPosition => new Vector3(respawnX, respawnY, respawnZ);

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Public function to respawn a GameObject (only for Player)
    public void Respawn(GameObject obj)
    {
        if (obj.CompareTag("Player"))
        {
            obj.transform.position = RespawnPosition;
            // Reset health if PlayerController exists
            PlayerController player = obj.GetComponent<PlayerController>();
            if (player != null)
            {
                player.health = player.healthMax;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Respawn(collision.gameObject);
    }
}
 