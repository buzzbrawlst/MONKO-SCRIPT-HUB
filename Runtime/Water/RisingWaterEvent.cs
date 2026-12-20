using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Monko.Water
{
    /// <summary>Moves a water surface upward over time and invokes an event on completion.</summary>
    public class RisingWaterEvent : MonoBehaviour
    {
        public float riseAmount = 8f;
        [Min(0.1f)] public float duration = 30f;
        public AnimationCurve easing = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        public UnityEvent onRiseComplete;

        private Coroutine running;
        private Vector3 initialPosition;

        private void Awake() => initialPosition = transform.position;

        public void BeginRise()
        {
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(RiseRoutine());
        }

        public void ResetWater()
        {
            if (running != null) StopCoroutine(running);
            running = null;
            transform.position = initialPosition;
        }

        private IEnumerator RiseRoutine()
        {
            Vector3 start = transform.position;
            Vector3 end = start + Vector3.up * riseAmount;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                transform.position = Vector3.LerpUnclamped(start, end, easing.Evaluate(t));
                yield return null;
            }
            transform.position = end;
            running = null;
            onRiseComplete?.Invoke();
        }
    }
}