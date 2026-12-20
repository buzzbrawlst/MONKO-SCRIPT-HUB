using System;
using UnityEngine;
using UnityEngine.Events;

namespace Monko.Horror
{
    /// <summary>Chooses a weighted scare event while respecting a global cooldown.</summary>
    public class ScareDirector : MonoBehaviour
    {
        [Serializable]
        public class ScareEvent
        {
            public string eventName;
            [Min(0f)] public float weight = 1f;
            public UnityEvent onTrigger;
        }

        public ScareEvent[] events;
        [Min(0f)] public float cooldown = 20f;
        public bool triggerOnStart;
        private float nextAllowedTime;

        private void Start()
        {
            if (triggerOnStart) TryTriggerRandomScare();
        }

        public void TryTriggerRandomScare()
        {
            if (Time.time < nextAllowedTime || events == null || events.Length == 0) return;

            float total = 0f;
            foreach (ScareEvent item in events)
                if (item != null) total += Mathf.Max(0f, item.weight);

            if (total <= 0f) return;

            float roll = UnityEngine.Random.Range(0f, total);
            foreach (ScareEvent item in events)
            {
                if (item == null) continue;
                roll -= Mathf.Max(0f, item.weight);
                if (roll <= 0f)
                {
                    nextAllowedTime = Time.time + cooldown;
                    item.onTrigger?.Invoke();
                    return;
                }
            }
        }
    }
}