using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossController : MonoBehaviour
{
    [Header("Patrol Settings")]
    public Vector3 patrolCenter; // Center point for patrol
    public float patrolDistance = 5f; // Distance to patrol from center
    public float patrolSpeed = 2f; // Speed of movement during patrol
    private Vector3 targetPosition; // Current target position
    private bool movingRight = true; // Direction of patrol
    private bool goingToEnd = true; // Flag to track if moving to end or back to center

    [Header("Animation Settings")]
    public Animator animator; // Animator component for boss animations
    private bool isAttacking = false; // Flag to track if boss is attacking

    [Header("Damage Settings")]
    public int damageAmount = 10; // Damage dealt to player on collision
    public float damageCooldown = 1f; // Time between damage applications
    private float lastDamageTime; // Timestamp of last damage

    [Header("Projectile Attack Settings")]
    public GameObject projectilePrefab; // Prefab for the projectile attack
    public float projectileDistance = 10f; // Distance in front of boss to spawn projectile
    public float projectileAttackInterval = 5f; // Time between projectile attacks
    public float projectileDetectionRange = 10f; // Range to detect player for projectile attack
    private float lastProjectileAttackTime; // Timestamp of last projectile attack
    public Transform attackTarget; // Target to attack (e.g., player)

    [Header("Chase Settings")]
    public float chaseMinDistance = 5f; // Minimum distance to start chasing the player

    [Header("Health Settings")]
    public int maxHealth = 300; // Maximum health of the boss
    public int currentHealth; // Current health of the boss

    // Start is called before the first frame update
    void Start()
    {
        // Ensure the boss has the "Enemy" tag
        if (gameObject.tag != "Enemy")
        {
            gameObject.tag = "Enemy";
        }

        // Initialize patrol center if not set
        if (patrolCenter == Vector3.zero)
        {
            patrolCenter = transform.position;
        }

        // Initialize target position
        targetPosition = patrolCenter + Vector3.right * patrolDistance;

        // Initialize health
        currentHealth = maxHealth;

        // Initialize last times
        lastDamageTime = Time.time;
        lastProjectileAttackTime = Time.time;

        // Set attack target to Player
        attackTarget = GameObject.FindGameObjectWithTag("Player")?.transform;
        Debug.Log("Attack target found: " + (attackTarget != null));
        Debug.Log("Projectile prefab assigned: " + (projectilePrefab != null));
    }

    // Update is called once per frame
    void Update()
    {
        if (attackTarget != null)
        {
            float distance = Vector3.Distance(transform.position, attackTarget.position);
            if (distance < chaseMinDistance)
            {
                // Chase the target
                Vector3 direction = (attackTarget.position - transform.position).normalized;
                transform.position += direction * patrolSpeed * Time.deltaTime;

                // Face the direction of the target
                transform.localScale = new Vector3(attackTarget.position.x < transform.position.x ? -1 : 1, 1, 1);

                // Set idle animation if not attacking
                if (!isAttacking)
                {
                    SetIdle();
                }
            }
            else
            {
                Patrol();
            }
        }
        else
        {
            Patrol();
        }
        CheckProjectileAttack();
    }

    // Patrol mechanism: Move to end, then back to center
    void Patrol()
    {
        // Move towards the target position
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, patrolSpeed * Time.deltaTime);

        // Face the direction of movement
        transform.localScale = new Vector3(movingRight ? 1 : -1, 1, 1);

        // Set idle animation if not attacking
        if (!isAttacking)
        {
            SetIdle();
        }

        // Check if reached the target position
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            if (goingToEnd)
            {
                // Reached the end, now go back to center
                goingToEnd = false;
                targetPosition = patrolCenter;
                movingRight = !movingRight; // Flip direction for next cycle
            }
            else
            {
                // Reached the center, now go to the end again
                goingToEnd = true;
                targetPosition = patrolCenter + (movingRight ? Vector3.right : Vector3.left) * patrolDistance;
            }
        }
    }

    // Check if it's time to perform a projectile attack
    void CheckProjectileAttack()
    {
        if (attackTarget != null && Time.time - lastProjectileAttackTime >= projectileAttackInterval)
        {
            float distanceToTarget = Vector3.Distance(transform.position, attackTarget.position);
            Debug.Log("Distance to target: " + distanceToTarget + ", Detection range: " + projectileDetectionRange);
            if (distanceToTarget <= projectileDetectionRange)
            {
                Debug.Log("Performing projectile attack");
                PerformProjectileAttack();
                lastProjectileAttackTime = Time.time;
            }
        }
    }

    // Perform the projectile attack by instantiating the prefab
    void PerformProjectileAttack()
    {
        isAttacking = true;
        SetAttack();

        if (projectilePrefab != null)
        {
            Vector3 spawnPosition;
            Quaternion spawnRotation;

            if (attackTarget != null)
            {
                // Calculate direction towards the target
                Vector3 direction = (attackTarget.position - transform.position).normalized;
                spawnPosition = transform.position + direction * projectileDistance;
                spawnRotation = Quaternion.LookRotation(direction);
            }
            else
            {
                // Default to forward direction if no target
                spawnPosition = transform.position + transform.forward * projectileDistance;
                spawnRotation = transform.rotation;
            }

            GameObject projectile = Instantiate(projectilePrefab, spawnPosition, spawnRotation);
            Debug.Log("Projectile instantiated at: " + spawnPosition);
            Bullet bulletScript = projectile.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                Vector2 direction = new Vector2((attackTarget.position - transform.position).normalized.x, (attackTarget.position - transform.position).normalized.y);
                Debug.Log("Launching bullet with direction: " + direction);
                bulletScript.Launch(direction, "Player", 10f, 10);
            }
            else
            {
                Debug.Log("Bullet script not found on projectile");
            }
        }

        // Reset attacking flag after a short delay (assuming attack animation duration)
        StartCoroutine(ResetAttackingFlag(1f)); // Adjust time based on animation length
    }

    // Damage mechanism: On collision with player, apply damage
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && Time.time - lastDamageTime >= damageCooldown)
        {
            // Send damage message to player (assuming player has a TakeDamage method)
            collision.gameObject.SendMessage("TakeDamage", damageAmount, SendMessageOptions.DontRequireReceiver);
            lastDamageTime = Time.time;
        }
    }

    // Public method to take damage (can be called by projectiles, etc.)
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Method called when boss dies
    private void Die()
    {
        // Add death effects, animations, etc. here
        Destroy(gameObject);
    }

    // Set the boss to idle animation
    private void SetIdle()
    {
        if (animator != null)
        {
            animator.SetBool("IsIdle", true);
            animator.SetBool("IsAttacking", false);
        }
    }

    // Set the boss to attack animation
    private void SetAttack()
    {
        if (animator != null)
        {
            animator.SetBool("IsIdle", false);
            animator.SetBool("IsAttacking", true);
        }
    }

    // Coroutine to reset the attacking flag after animation
    private IEnumerator ResetAttackingFlag(float delay)
    {
        yield return new WaitForSeconds(delay);
        isAttacking = false;
    }
}
