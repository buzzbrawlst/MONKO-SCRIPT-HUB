using UnityEngine;

namespace Monko.Horror
{
    /// <summary>Vision-cone and sound detection for a NavMesh creature.</summary>
    public class CreatureSense : MonoBehaviour
    {
        [Header("Vision")]
        public Transform target;
        public string targetTag = "Player";
        [Min(0.5f)] public float viewDistance = 18f;
        [Range(1f, 180f)] public float viewAngle = 100f;
        public LayerMask visionBlockers = ~0;
        [Min(0.02f)] public float scanInterval = 0.12f;
        public Vector3 eyeOffset = new Vector3(0f, 1.4f, 0f);
        public Vector3 targetOffset = new Vector3(0f, 1f, 0f);

        [Header("Hearing")]
        public float hearingMultiplier = 1f;

        public bool CanSeeTarget { get; private set; }
        public Vector3 LastKnownPosition { get; private set; }
        public bool HasInvestigationPoint { get; private set; }

        private float nextScan;

        private void OnEnable() => NoiseEmitter.NoiseMade += OnNoiseMade;
        private void OnDisable() => NoiseEmitter.NoiseMade -= OnNoiseMade;

        private void Update()
        {
            if (Time.time < nextScan) return;
            nextScan = Time.time + scanInterval;

            if (target == null)
            {
                GameObject candidate = GameObject.FindGameObjectWithTag(targetTag);
                if (candidate != null) target = candidate.transform;
            }

            CanSeeTarget = target != null && IsTargetVisible();
            if (CanSeeTarget)
            {
                LastKnownPosition = target.position;
                HasInvestigationPoint = true;
            }
        }

        private bool IsTargetVisible()
        {
            if (target == null || IsTargetHidden()) return false;

            Vector3 origin = transform.position + eyeOffset;
            Vector3 destination = target.position + targetOffset;
            Vector3 toTarget = destination - origin;

            if (toTarget.sqrMagnitude > viewDistance * viewDistance) return false;
            if (Vector3.Angle(transform.forward, toTarget) > viewAngle * 0.5f) return false;

            if (Physics.Raycast(origin, toTarget.normalized, out RaycastHit hit,
                toTarget.magnitude, visionBlockers, QueryTriggerInteraction.Ignore))
            {
                return hit.transform == target || hit.transform.IsChildOf(target);
            }

            return true;
        }

        private bool IsTargetHidden()
        {
            HidingSpot hidingSpot = target.GetComponentInParent<HidingSpot>();
            return hidingSpot != null && hidingSpot.IsOccupiedBy(target.gameObject);
        }

        private void OnNoiseMade(Vector3 position, float radius, GameObject source)
        {
            if (source == gameObject || radius <= 0f) return;
            float effectiveRadius = radius * hearingMultiplier;
            if ((position - transform.position).sqrMagnitude > effectiveRadius * effectiveRadius) return;

            LastKnownPosition = position;
            HasInvestigationPoint = true;
        }

        public void ClearInvestigationPoint() => HasInvestigationPoint = false;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, viewDistance);
            Vector3 left = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
            Vector3 right = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;
            Gizmos.DrawRay(transform.position + eyeOffset, left * viewDistance);
            Gizmos.DrawRay(transform.position + eyeOffset, right * viewDistance);
        }
    }
}