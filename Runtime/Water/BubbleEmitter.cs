using System.Collections;
using UnityEngine;

namespace Monko.Water
{
    /// <summary>Periodically emits bubbles at random points inside a box-shaped water region.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class BubbleEmitter : MonoBehaviour
    {
        public ParticleSystem bubblePrefab;
        [Min(0.05f)] public float interval = 0.5f;
        [Min(1)] public int bubblesPerBurst = 2;
        public Vector2 randomScale = new Vector2(0.7f, 1.3f);
        private BoxCollider box;

        private void Awake() => box = GetComponent<BoxCollider>();
        private IEnumerator Start()
        {
            while (enabled)
            {
                yield return new WaitForSeconds(interval);
                EmitBurst();
            }
        }

        public void EmitBurst()
        {
            if (bubblePrefab == null || box == null) return;
            for (int i = 0; i < bubblesPerBurst; i++)
            {
                Vector3 local = box.center + new Vector3(
                    Random.Range(-box.size.x * 0.5f, box.size.x * 0.5f),
                    Random.Range(-box.size.y * 0.5f, box.size.y * 0.5f),
                    Random.Range(-box.size.z * 0.5f, box.size.z * 0.5f));
                Vector3 world = transform.TransformPoint(local);
                ParticleSystem bubbles = Instantiate(bubblePrefab, world, Quaternion.identity);
                float scale = Random.Range(randomScale.x, randomScale.y);
                bubbles.transform.localScale *= scale;
                bubbles.Play();
                Destroy(bubbles.gameObject, 8f);
            }
        }
    }
}