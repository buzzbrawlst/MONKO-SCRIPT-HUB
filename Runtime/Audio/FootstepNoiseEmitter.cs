using UnityEngine;
using Monko.Horror;

namespace Monko.Audio
{
    /// <summary>Animation-event hook that turns a footstep into a sound AI can hear.</summary>
    [RequireComponent(typeof(NoiseEmitter))]
    public class FootstepNoiseEmitter : MonoBehaviour
    {
        public float walkNoiseRadius = 7f;
        public float runNoiseRadius = 14f;
        private NoiseEmitter emitter;

        private void Awake() => emitter = GetComponent<NoiseEmitter>();

        // Add this method as an Animation Event, or call it from your own locomotion audio code.
        public void Footstep()
        {
            emitter.MakeNoise(walkNoiseRadius);
        }

        public void RunningFootstep()
        {
            emitter.MakeNoise(runNoiseRadius);
        }
    }
}