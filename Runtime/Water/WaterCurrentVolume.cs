using System.Collections.Generic;
using UnityEngine;

namespace Monko.Water
{
    /// <summary>Pushes Rigidbody props through a trigger volume in a chosen direction.</summary>
    [RequireComponent(typeof(Collider))]
    public class WaterCurrentVolume : MonoBehaviour
    {
        public Vector3 localDirection = Vector3.forward;
        [Min(0f)] public float acceleration = 4f;
        [Min(0f)] public float maxSpeed = 5f;
        public bool useWorldDirection;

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
            Vector3 direction = useWorldDirection ? localDirection : transform.TransformDirection(localDirection);
            direction = direction.sqrMagnitude > 0.001f ? direction.normalized : Vector3.zero;
            bodies.RemoveWhere(body => body == null || !body.gameObject.activeInHierarchy);
            foreach (Rigidbody body in bodies)
            {
                if (body.isKinematic || direction == Vector3.zero) continue;
                Vector3 along = Vector3.Project(body.linearVelocity, direction);
                if (along.magnitude < maxSpeed)
                    body.AddForce(direction * acceleration, ForceMode.Acceleration);
            }
        }
    }
}