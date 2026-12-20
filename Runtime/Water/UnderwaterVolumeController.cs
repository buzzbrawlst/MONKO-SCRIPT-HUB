using UnityEngine;
using UnityEngine.Rendering;

namespace Monko.Water
{
    /// <summary>Blends a local URP/HDRP Volume while the tagged player is underwater.</summary>
    [RequireComponent(typeof(Collider))]
    public class UnderwaterVolumeController : MonoBehaviour
    {
        public Volume underwaterVolume;
        public string playerTag = "Player";
        [Min(0.01f)] public float blendSpeed = 2f;
        [Range(0f, 1f)] public float targetWeight = 1f;

        private int occupants;

        private void Reset() => GetComponent<Collider>().isTrigger = true;

        private void Update()
        {
            if (underwaterVolume == null) return;
            float target = occupants > 0 ? targetWeight : 0f;
            underwaterVolume.weight = Mathf.MoveTowards(
                underwaterVolume.weight, target, blendSpeed * Time.deltaTime);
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