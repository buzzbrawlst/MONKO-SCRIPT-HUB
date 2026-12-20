using UnityEngine;

namespace Monko.Weather
{
    /// <summary>Lightweight transform sway for a tree or foliage pivot. Put pivot at the trunk base.</summary>
    public class TreeSway : MonoBehaviour
    {
        [Min(0f)] public float swayAngle = 2f;
        [Min(0f)] public float swaySpeed = 0.8f;
        public Vector2 phaseOffset = new Vector2(0f, 1.7f);

        private Quaternion initialRotation;
        private float phase;

        private void Start()
        {
            initialRotation = transform.localRotation;
            phase = Random.value * Mathf.PI * 2f;
        }

        private void Update()
        {
            float x = Mathf.Sin(Time.time * swaySpeed + phase) * swayAngle;
            float z = Mathf.Sin(Time.time * swaySpeed + phase + phaseOffset.y) * swayAngle;
            transform.localRotation = initialRotation * Quaternion.Euler(x, 0f, z);
        }
    }
}