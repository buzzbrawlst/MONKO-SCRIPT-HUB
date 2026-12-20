using System.Collections.Generic;
using UnityEngine;

namespace Monko.Water
{
    /// <summary>Directional Rigidbody force field for a waterfall or strong stream.</summary>
    [RequireComponent(typeof(Collider))]
    public class WaterfallForceField : MonoBehaviour
    {
        public Transform forceDirection;
        [Min(0f)] public float force = 12f;
        [Min(0f)] public float upwardLift;
        private readonly HashSet<Rigidbody> bodies = new HashSet<Rigidbody>();

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (other.attachedRigidbody != null) bodies.Add(other.attachedRigidbody);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.attachedRigidbody != null) bodies.Remove(other.attachedRigidbody);
        }

        private void FixedUpdate()
        {
            bodies.RemoveWhere(body => body == null || !body.gameObject.activeInHierarchy);
            Vector3 direction = forceDirection != null ? forceDirection.forward : transform.forward;
            Vector3 acceleration = direction.normalized * force + Vector3.up * upwardLift;
            foreach (Rigidbody body in bodies)
                if (!body.isKinematic) body.AddForce(acceleration, ForceMode.Acceleration);
        }
    }
}