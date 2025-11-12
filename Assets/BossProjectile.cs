using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossProjectile : MonoBehaviour
{
    public float speed = 10f; // Speed of the projectile
    public int damage = 10; // Damage dealt to the player
    private Transform target; // Target to move towards

    void Start()
    {
        // Find the player as target
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
        }
        else
        {
            // If no player, destroy after some time
            Destroy(gameObject, 5f);
        }
    }

    void Update()
    {
        if (target != null)
        {
            // Move towards the target
            transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

            // Check if close enough to hit
            if (Vector3.Distance(transform.position, target.position) < 0.5f)
            {
                HitPlayer();
            }
        }
    }

    void HitPlayer()
    {
        // Deal damage to the player
        if (target != null)
        {
            PlayerController player = target.GetComponent<PlayerController>();
            if (player != null)
            {
                player.DamagedBy(damage);
            }
        }

        // Destroy the projectile
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HitPlayer();
        }
    }
}
