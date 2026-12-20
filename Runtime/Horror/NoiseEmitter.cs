using System;
using UnityEngine;

namespace Monko.Horror
{
    /// <summary>Call MakeNoise from footsteps, dropped objects, doors, etc.</summary>
    public class NoiseEmitter : MonoBehaviour
    {
        public static event Action<Vector3, float, GameObject> NoiseMade;

        [Min(0.1f)] public float defaultRadius = 12f;
        public bool emitOnStart;
        public bool emitOnEnable;

        private void Start()
        {
            if (emitOnStart) MakeNoise();
        }

        private void OnEnable()
        {
            if (emitOnEnable) MakeNoise();
        }

        public void MakeNoise()
        {
            MakeNoise(defaultRadius);
        }

        public void MakeNoise(float radius)
        {
            NoiseMade?.Invoke(transform.position, Mathf.Max(0f, radius), gameObject);
        }
    }
}