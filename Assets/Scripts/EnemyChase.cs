using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyChase : MonoBehaviour
{
    public Transform player;
    public float attackDistance = 2f;
    public float attackCooldown = 1.5f;
    public int damage = 1;

    private NavMeshAgent agent;
    private float nextAttackTime;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position, player.position
        );

        if (distance > attackDistance)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            agent.isStopped = true;

            if (Time.time >= nextAttackTime)
            {
                PlayerHealth healthScript =
                    player.GetComponent<PlayerHealth>();

                if (healthScript != null)
                {
                    healthScript.TakeDamage(damage);
                }

                nextAttackTime = Time.time + attackCooldown;
            }
        }
    }
}

