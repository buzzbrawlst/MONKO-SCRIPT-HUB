using UnityEngine;

namespace Monko.Weather
{
    /// <summary>Controls a Unity WindZone and exposes a simple intensity method.</summary>
    [RequireComponent(typeof(WindZone))]
    public class WindZoneController : MonoBehaviour
    {
        public float baseMain = 1f;
        public float gustAmount = 0.5f;
        [Min(0.01f)] public float gustFrequency = 0.4f;
        private WindZone wind;

        private void Awake() => wind = GetComponent<WindZone>();

        private void Update()
        {
            float gust = (Mathf.Sin(Time.time * gustFrequency) + 1f) * 0.5f;
            wind.windMain = Mathf.Max(0f, baseMain + gust * gustAmount);
        }

        public void SetIntensity(float intensity)
        {
            baseMain = Mathf.Max(0f, intensity);
        }
    }
}