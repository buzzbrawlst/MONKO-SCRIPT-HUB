using UnityEngine;

namespace Monko.Water
{
    /// <summary>Gently bobs and rotates a non-physics environmental prop at the water surface.</summary>
    public class FloatingDebris : MonoBehaviour
    {
        public float bobHeight = 0.12f;
        public float bobFrequency = 1.2f;
        public float rotationAmount = 5f;
        public Vector3 rotationAxis = Vector3.up;

        private Vector3 startPosition;
        private Quaternion startRotation;
        private float phase;

        private void Start()
        {
            startPosition = transform.position;
            startRotation = transform.rotation;
            phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            float wave = Mathf.Sin(Time.time * bobFrequency + phase);
            transform.position = startPosition + Vector3.up * (wave * bobHeight);
            transform.rotation = startRotation * Quaternion.AngleAxis(
                wave * rotationAmount, rotationAxis.normalized);
        }
    }
}