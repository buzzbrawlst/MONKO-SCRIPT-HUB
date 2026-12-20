using UnityEngine;
using UnityEngine.Rendering;

namespace Monko.Weather
{
    /// <summary>Fades a local render-pipeline Volume as the tagged player enters its trigger.</summary>
    [RequireComponent(typeof(Collider))]
    public class LocalFogVolume : MonoBehaviour
    {
        public Volume fogVolume;
        public string playerTag = "Player";
        [Min(0.01f)] public float fadeSpeed = 1.5f;
        [Range(0f, 1f)] public float insideWeight = 1f;
        private int occupants;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void Update()
        {
            if (fogVolume == null) return;
            fogVolume.weight = Mathf.MoveTowards(fogVolume.weight,
                occupants > 0 ? insideWeight : 0f, fadeSpeed * Time.deltaTime);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(playerTag)) occupants++;
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag(playerTag)) occupants = Mathf.Max(0, occupants - 1);
        }
    }
}