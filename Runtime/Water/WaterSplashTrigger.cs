using UnityEngine;

namespace Monko.Water
{
    /// <summary>Plays a splash when a tagged object enters or exits the water volume.</summary>
    [RequireComponent(typeof(Collider))]
    public class WaterSplashTrigger : MonoBehaviour
    {
        public string targetTag = "Player";
        public ParticleSystem splashParticles;
        public AudioSource splashAudio;
        public bool splashOnExit = true;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(targetTag)) PlaySplash(other.ClosestPoint(transform.position));
        }

        private void OnTriggerExit(Collider other)
        {
            if (splashOnExit && other.CompareTag(targetTag))
                PlaySplash(other.ClosestPoint(transform.position));
        }

        private void PlaySplash(Vector3 position)
        {
            if (splashParticles != null)
            {
                splashParticles.transform.position = position;
                splashParticles.Play();
            }
            if (splashAudio != null) splashAudio.Play();
        }
    }
}