using UnityEngine;

namespace Monko.Weather
{
    /// <summary>Rotates a directional light through a configurable day/night loop.</summary>
    public class DayNightCycle : MonoBehaviour
    {
        public Light sun;
        [Min(1f)] public float fullCycleMinutes = 12f;
        [Range(0f, 1f)] public float startingTime = 0.25f;
        public Gradient sunColour = new Gradient();
        public AnimationCurve sunIntensity = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
        public bool run = true;

        private float timeOfDay;

        private void Start()
        {
            timeOfDay = startingTime;
            ApplyLighting();
        }

        private void Update()
        {
            if (run) timeOfDay = Mathf.Repeat(timeOfDay + Time.deltaTime / (fullCycleMinutes * 60f), 1f);
            ApplyLighting();
        }

        public void SetTimeOfDay(float normalizedTime)
        {
            timeOfDay = Mathf.Repeat(normalizedTime, 1f);
            ApplyLighting();
        }

        private void ApplyLighting()
        {
            if (sun == null) return;
            sun.transform.rotation = Quaternion.Euler((timeOfDay * 360f) - 90f, 170f, 0f);
            float daylight = Mathf.Clamp01(Mathf.Sin(timeOfDay * Mathf.PI));
            sun.intensity = sunIntensity.Evaluate(daylight);
            sun.color = sunColour.Evaluate(daylight);
        }
    }
}