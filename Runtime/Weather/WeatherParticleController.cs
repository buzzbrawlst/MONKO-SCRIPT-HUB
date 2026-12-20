using UnityEngine;

namespace Monko.Weather
{
    /// <summary>Reusable rain or snow ParticleSystem controller with runtime intensity.</summary>
    [RequireComponent(typeof(ParticleSystem))]
    public class WeatherParticleController : MonoBehaviour
    {
        [Min(0f)] public float baseEmissionRate = 80f;
        [Range(0f, 3f)] public float intensity = 1f;
        public bool playOnStart = true;
        private ParticleSystem particles;
        private ParticleSystem.EmissionModule emission;

        private void Awake()
        {
            particles = GetComponent<ParticleSystem>();
            emission = particles.emission;
        }

        private void Start()
        {
            if (playOnStart) particles.Play();
            ApplyIntensity();
        }

        public void SetIntensity(float value)
        {
            intensity = Mathf.Clamp(value, 0f, 3f);
            ApplyIntensity();
        }

        public void EnableWeather()
        {
            if (!particles.isPlaying) particles.Play();
        }

        public void DisableWeather()
        {
            particles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        private void ApplyIntensity()
        {
            emission.rateOverTime = baseEmissionRate * intensity;
        }
    }
}