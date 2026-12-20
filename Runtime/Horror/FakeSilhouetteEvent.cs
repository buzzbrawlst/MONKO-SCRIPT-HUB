using System.Collections;
using UnityEngine;

namespace Monko.Horror
{
    /// <summary>Briefly displays a distant silhouette at one of several authored points.</summary>
    public class FakeSilhouetteEvent : MonoBehaviour
    {
        public GameObject silhouettePrefab;
        public Transform[] appearancePoints;
        [Min(0.1f)] public float visibleDuration = 1.2f;
        public bool facePlayer = true;
        public string playerTag = "Player";

        private GameObject activeSilhouette;

        public void Play()
        {
            if (silhouettePrefab == null || appearancePoints == null || appearancePoints.Length == 0) return;
            StopAllCoroutines();
            if (activeSilhouette != null) Destroy(activeSilhouette);
            StartCoroutine(ShowRoutine());
        }

        private IEnumerator ShowRoutine()
        {
            Transform point = appearancePoints[Random.Range(0, appearancePoints.Length)];
            if (point == null) yield break;

            activeSilhouette = Instantiate(silhouettePrefab, point.position, point.rotation);
            if (facePlayer)
            {
                GameObject player = GameObject.FindGameObjectWithTag(playerTag);
                if (player != null)
                {
                    Vector3 direction = player.transform.position - activeSilhouette.transform.position;
                    direction.y = 0f;
                    if (direction.sqrMagnitude > 0.001f)
                        activeSilhouette.transform.rotation = Quaternion.LookRotation(direction);
                }
            }

            yield return new WaitForSeconds(visibleDuration);
            if (activeSilhouette != null) Destroy(activeSilhouette);
            activeSilhouette = null;
        }
    }
}