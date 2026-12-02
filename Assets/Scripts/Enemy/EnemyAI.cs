using UnityEngine;
using UnityEngine.AI;

namespace CoreEscape
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class EnemyAI : Actor
    {
        [SerializeField] private Health player;
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private LayerMask sightObstacles;
        [SerializeField, Min(1)] private float detectionRadius = 14f;
        [SerializeField, Min(0.1f)] private float attackRadius = 1.65f;
        [SerializeField, Min(1)] private int damage = 50;
        [SerializeField, Min(0.1f)] private float attackInterval = 1f;
        private NavMeshAgent agent;
        private int patrolIndex;
        private float nextAttack;
        private bool chasing;

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            // Поверхность NavMesh уже зарегистрирована после загрузки сцены.
            agent.enabled = true;
            agent.speed = Speed;
            GoToPatrolPoint();
        }

        private void Update()
        {
            if (!agent.isOnNavMesh || player.Current <= 0)
                return;

            Vector3 playerPosition = player.transform.position;
            float distanceSquared = DistanceSquaredTo(playerPosition);
            bool visible = distanceSquared <= detectionRadius * detectionRadius &&
                !Physics.Linecast(transform.position + Vector3.up,
                    playerPosition + Vector3.up, sightObstacles, QueryTriggerInteraction.Ignore);

            if (visible)
            {
                chasing = true;
                agent.SetDestination(playerPosition);
                if (distanceSquared <= attackRadius * attackRadius && Time.time >= nextAttack)
                {
                    nextAttack = Time.time + attackInterval;
                    player.TakeDamage(damage);
                }
                return;
            }

            if (chasing)
            {
                chasing = false;
                GoToPatrolPoint();
            }
            else if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.2f)
            {
                patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
                GoToPatrolPoint();
            }
        }

        private void GoToPatrolPoint()
        {
            if (agent.isOnNavMesh)
                agent.SetDestination(patrolPoints[patrolIndex].position);
        }
    }
}
