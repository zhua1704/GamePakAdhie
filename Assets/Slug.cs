using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Slug : EnemyController
{
    [Header("Slug")]
    [SerializeField] SpriteRenderer graphic;

    [SerializeField] private float chaseMinDistance;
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
}
