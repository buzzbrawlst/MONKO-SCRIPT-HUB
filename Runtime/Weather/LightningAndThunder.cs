using System.Collections;
using UnityEngine;

namespace Monko.Weather
{
    /// <summary>Creates a brief directional-light flash followed by delayed thunder audio.</summary>
    public class LightningAndThunder : MonoBehaviour
    {
        public Light lightningLight;
        public AudioSource thunderAudio;
        [Min(0.05f)] public float flashDuration = 0.12f;
        public Vector2 thunderDelay = new Vector2(0.5f, 2.5f);
        [Min(0f)] public float flashIntensity = 5f;
        private float originalIntensity;
        private Coroutine flashRoutine;

        private void Awake()
        {
            if (lightningLight != null)
            {
                originalIntensity = lightningLight.intensity;
                lightningLight.enabled = false;
            }
        }

        public void Strike()
        {
            if (flashRoutine != null) StopCoroutine(flashRoutine);
            flashRoutine = StartCoroutine(StrikeRoutine());
        }

        private IEnumerator StrikeRoutine()
        {
            if (lightningLight != null)
            {
                lightningLight.enabled = true;
                lightningLight.intensity = flashIntensity;
                yield return new WaitForSeconds(flashDuration);
                lightningLight.intensity = originalIntensity;
                lightningLight.enabled = false;
            }

            float delay = Random.Range(Mathf.Min(thunderDelay.x, thunderDelay.y),
                Mathf.Max(thunderDelay.x, thunderDelay.y));
            yield return new WaitForSeconds(delay);
            if (thunderAudio != null) thunderAudio.Play();
            flashRoutine = null;
        }
    }
}