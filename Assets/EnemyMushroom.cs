using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMushroom : EnemyController
{
    [Header("Mushroom")]
    [SerializeField] SpriteRenderer graphic;

    [SerializeField] GameObject bulletPrefab;
    [SerializeField] private float bulletSpeed;

    [SerializeField] private float attackMinDistance;
    [SerializeField] private float chaseMinDistance;
    [SerializeField] private float attackTimeMax;

    [SerializeField] private Vector3 shootOffset;
    private float attackTime = 0;

    [Header("Patrol")]
    [SerializeField] private float patrolSpeed = 2f;
    [SerializeField] private Vector3 centerPoint;
    [SerializeField] private float patrolRadius = 2f;

    private float patrolAngle = 0f;

    void Start()
    {
        centerPoint = transform.position;
    }

    protected override void Movement()
    {
        if (attackTarget)
        {
            float distance = Vector2.Distance(transform.position, attackTarget.position);
            if (distance < chaseMinDistance)
            {
                // Chase the target
                Vector3 direction = (attackTarget.position - transform.position).normalized;
                transform.position += direction * patrolSpeed * Time.deltaTime;

                if (attackTarget.position.x < transform.position.x)
                {
                    graphic.flipX = true;
                } else
                {
                    graphic.flipX = false;
                }

                if (distance < attackMinDistance)
                {
                    if (attackTime < 0)
                    {
                        Shoot();
                        attackTime = attackTimeMax;
                    }

                    attackTime -= Time.deltaTime;
                }
                return;
            }
        }

        // Patrol logic - circular around center
        patrolAngle += patrolSpeed * Time.deltaTime;
        Vector3 offset = new Vector3(Mathf.Cos(patrolAngle), 0, Mathf.Sin(patrolAngle)) * patrolRadius;
        transform.position = centerPoint + offset;

        // Flip graphic based on horizontal movement direction
        graphic.flipX = offset.x < 0;
    }

    void Shoot()
    {
        int direction = (graphic.flipX == false ? 1 : -1);

        Vector3 shootOffsetDirection = shootOffset;

        if (direction < 0)
        {
            shootOffsetDirection.x *= -1;
        }

        Vector3 shootPos = transform.position + shootOffsetDirection;

        GameObject bulletObj = Instantiate(bulletPrefab, shootPos, Quaternion.identity);
        Bullet bullet = bulletObj.GetComponent<Bullet>();
        bullet.Launch(new Vector2(direction, 0), "Player", bulletSpeed, attack);
    }
}