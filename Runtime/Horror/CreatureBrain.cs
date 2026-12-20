using UnityEngine;
using UnityEngine.AI;

namespace Monko.Horror
{
    /// <summary>Patrol, chase and last-known-position search for a NavMeshAgent creature.</summary>
    [RequireComponent(typeof(NavMeshAgent), typeof(CreatureSense))]
    public class CreatureBrain : MonoBehaviour
    {
        public enum BrainState { Patrol, Chase, Investigate, Search }

        [Header("Patrol")]
        public Transform[] patrolPoints;
        public float patrolWait = 1.5f;
        [Header("Movement")]
        public float patrolSpeed = 2.2f;
        public float chaseSpeed = 4.2f;
        public float investigateSpeed = 3f;
        [Header("Search")]
        public float searchDuration = 5f;
        public float searchRadius = 3f;
        public float arrivalDistance = 0.8f;

        public BrainState State { get; private set; } = BrainState.Patrol;

        private NavMeshAgent agent;
        private CreatureSense sense;
        private int patrolIndex;
        private float waitUntil;
        private float searchUntil;
        private Vector3 searchCentre;
        private bool hasDestination;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            sense = GetComponent<CreatureSense>();
        }

        private void Start() => SetNextPatrolPoint();

        private void Update()
        {
            if (sense.CanSeeTarget)
            {
                State = BrainState.Chase;
                agent.speed = chaseSpeed;
                agent.isStopped = false;
                agent.SetDestination(sense.target.position);
                hasDestination = true;
                return;
            }

            if (State == BrainState.Chase)
            {
                State = BrainState.Investigate;
                searchCentre = sense.LastKnownPosition;
                SetDestination(searchCentre, investigateSpeed);
            }

            if (sense.HasInvestigationPoint && State == BrainState.Patrol)
            {
                State = BrainState.Investigate;
                searchCentre = sense.LastKnownPosition;
                SetDestination(searchCentre, investigateSpeed);
            }

            if (State == BrainState.Investigate)
            {
                if (HasArrived())
                {
                    State = BrainState.Search;
                    searchUntil = Time.time + searchDuration;
                    agent.isStopped = true;
                }
            }
            else if (State == BrainState.Search)
            {
                if (Time.time >= searchUntil)
                {
                    sense.ClearInvestigationPoint();
                    State = BrainState.Patrol;
                    agent.isStopped = false;
                    SetNextPatrolPoint();
                }
            }
            else if (State == BrainState.Patrol)
            {
                if (HasArrived())
                {
                    if (waitUntil <= 0f) waitUntil = 0f;
                    if (Time.time >= waitUntil)
                    {
                        waitUntil = 0f;
                        SetNextPatrolPoint();
                    }
                }
            }
        }

        private void SetNextPatrolPoint()
        {
            if (patrolPoints == null || patrolPoints.Length == 0) return;
            Transform point = patrolPoints[patrolIndex % patrolPoints.Length];
            patrolIndex++;
            if (point == null) return;
            State = BrainState.Patrol;
            SetDestination(point.position, patrolSpeed);
            waitUntil = Time.time + patrolWait;
        }

        private void SetDestination(Vector3 position, float speed)
        {
            agent.speed = speed;
            agent.isStopped = false;
            if (agent.isOnNavMesh)
            {
                agent.SetDestination(position);
                hasDestination = true;
            }
        }

        private bool HasArrived()
        {
            return hasDestination && agent.isOnNavMesh && !agent.pathPending &&
                   agent.remainingDistance <= Mathf.Max(arrivalDistance, agent.stoppingDistance);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.3f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(searchCentre, searchRadius);
        }
    }
}