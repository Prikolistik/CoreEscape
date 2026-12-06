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
        [SerializeField, Min(0.1f)] private float runSpeed = 6f;
        [SerializeField] private Animator visualAnimator;
        [SerializeField] private AudioLowPassFilter motorFilter;
        private NavMeshAgent agent;
        private int runArea;
        private int patrolIndex;
        private float nextAttack;
        private bool chasing;

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();
            runArea = NavMesh.GetAreaFromName("run");
            // Поверхность NavMesh уже зарегистрирована после загрузки сцены.
            agent.enabled = true;
            agent.speed = Speed;
            if (patrolPoints.Length > 0)
                GoToPatrolPoint();
        }

        private void Update()
        {
            if (player == null || !agent.isOnNavMesh || player.Current <= 0)
                return;

            Vector3 playerPosition = player.transform.position;
            float distanceSquared = DistanceSquaredTo(playerPosition);
            bool blocked = Physics.Linecast(transform.position + Vector3.up,
                playerPosition + Vector3.up, sightObstacles, QueryTriggerInteraction.Ignore);
            bool visible = distanceSquared <= detectionRadius * detectionRadius &&
                !blocked;

            bool inRunZone = runArea >= 0 && NavMesh.SamplePosition(agent.nextPosition,
                out NavMeshHit hit, 0.6f, agent.areaMask) && (hit.mask & (1 << runArea)) != 0;
            agent.speed = inRunZone ? runSpeed : Speed;
            if (visualAnimator != null)
                visualAnimator.SetBool("Moving", agent.velocity.sqrMagnitude > 0.05f);
            if (motorFilter != null)
            {
                float cutoff = blocked ? 125f : Mathf.Lerp(1800f, 160f, Mathf.InverseLerp(2f, 9f, Mathf.Sqrt(distanceSquared)));
                motorFilter.cutoffFrequency = Mathf.Lerp(motorFilter.cutoffFrequency, cutoff, 6f * Time.deltaTime);
            }

            if (visible)
            {
                chasing = true;
                agent.SetDestination(playerPosition);
                if (distanceSquared <= attackRadius * attackRadius && Time.time >= nextAttack)
                {
                    nextAttack = Time.time + attackInterval;
                    if (visualAnimator != null)
                        visualAnimator.SetTrigger("Attack");
                    player.TakeDamage(damage);
                }
                return;
            }

            if (patrolPoints.Length == 0)
                return;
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
