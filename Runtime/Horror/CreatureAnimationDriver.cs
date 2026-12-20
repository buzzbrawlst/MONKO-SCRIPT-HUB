using UnityEngine;
using UnityEngine.AI;

namespace Monko.Horror
{
    /// <summary>Maps NavMesh movement and CreatureBrain state into Animator parameters.</summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class CreatureAnimationDriver : MonoBehaviour
    {
        public Animator animator;
        public string speedParameter = "Speed";
        public string chaseParameter = "IsChasing";
        public string searchParameter = "IsSearching";
        public float dampTime = 0.12f;

        private NavMeshAgent agent;
        private CreatureBrain brain;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            brain = GetComponent<CreatureBrain>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
        }

        private void Update()
        {
            if (animator == null) return;
            float speed = agent.velocity.magnitude;
            if (!string.IsNullOrEmpty(speedParameter))
                animator.SetFloat(speedParameter, speed, dampTime, Time.deltaTime);

            if (brain != null)
            {
                if (!string.IsNullOrEmpty(chaseParameter))
                    animator.SetBool(chaseParameter, brain.State == CreatureBrain.BrainState.Chase);
                if (!string.IsNullOrEmpty(searchParameter))
                    animator.SetBool(searchParameter, brain.State == CreatureBrain.BrainState.Search);
            }
        }
    }
}