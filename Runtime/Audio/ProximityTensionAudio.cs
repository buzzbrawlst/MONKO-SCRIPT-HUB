using UnityEngine;

namespace Monko.Audio
{
    /// <summary>Fades a looping tension AudioSource in as a target gets closer.</summary>
    [RequireComponent(typeof(AudioSource))]
    public class ProximityTensionAudio : MonoBehaviour
    {
        public Transform target;
        public string targetTag = "Player";
        [Min(0.1f)] public float quietDistance = 20f;
        [Min(0.1f)] public float loudDistance = 2f;
        [Range(0f, 1f)] public float maxVolume = 0.8f;
        [Min(0.01f)] public float fadeSpeed = 2f;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.loop = true;
            source.volume = 0f;
            if (!source.isPlaying && source.clip != null) source.Play();
        }

        private void Update()
        {
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag(targetTag);
                if (player != null) target = player.transform;
            }

            float desired = 0f;
            if (target != null)
            {
                float distance = Vector3.Distance(transform.position, target.position);
                desired = Mathf.InverseLerp(quietDistance, loudDistance, distance) * maxVolume;
            }

            source.volume = Mathf.MoveTowards(source.volume, desired, fadeSpeed * Time.deltaTime);
        }
    }
}