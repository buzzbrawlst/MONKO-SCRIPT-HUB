using System.Collections.Generic;
using UnityEngine;

namespace Monko.Water
{
    /// <summary>Simple buoyancy for Rigidbody props inside a box-shaped water trigger.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class BuoyancyVolume : MonoBehaviour
    {
        [Min(0f)] public float buoyancyStrength = 1.15f;
        [Min(0f)] public float waterDrag = 1.5f;
        [Min(0f)] public float angularDrag = 1f;
        [Range(1, 5)] public int samplePoints = 3;

        private readonly HashSet<Rigidbody> bodies = new HashSet<Rigidbody>();
        private BoxCollider waterBox;

        private void Awake()
        {
            waterBox = GetComponent<BoxCollider>();
            waterBox.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            Rigidbody body = other.attachedRigidbody;
            if (body != null && !body.isKinematic) bodies.Add(body);
        }

        private void OnTriggerExit(Collider other)
        {
            Rigidbody body = other.attachedRigidbody;
            if (body != null) bodies.Remove(body);
        }

        private void FixedUpdate()
        {
            bodies.RemoveWhere(body => body == null || !body.gameObject.activeInHierarchy || body.isKinematic);
            foreach (Rigidbody body in bodies) ApplyBuoyancy(body);
        }

        private void ApplyBuoyancy(Rigidbody body)
        {
            Bounds bounds = body.GetComponent<Collider>() != null
                ? body.GetComponent<Collider>().bounds
                : new Bounds(body.worldCenterOfMass, Vector3.one * 0.5f);

            Vector3 localTop = transform.InverseTransformPoint(bounds.max);
            Vector3 localBottom = transform.InverseTransformPoint(bounds.min);
            Vector3 localWaterTop = waterBox.center + Vector3.Scale(waterBox.size, Vector3.up) * 0.5f;
            float waterY = transform.TransformPoint(localWaterTop).y;
            float submerged = Mathf.Clamp01((waterY - bounds.min.y) / Mathf.Max(0.01f, bounds.size.y));
            if (body.worldCenterOfMass.y > waterY && submerged <= 0f) return;

            float strength = buoyancyStrength * submerged;
            body.AddForce(-Physics.gravity * strength, ForceMode.Acceleration);
            body.AddForce(-body.linearVelocity * waterDrag * submerged, ForceMode.Acceleration);
            body.AddTorque(-body.angularVelocity * angularDrag * submerged, ForceMode.Acceleration);
        }
    }
}