using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Monko.Horror
{
    /// <summary>Spawns a creature prefab at a random valid spawn point up to a configured cap.</summary>
    public class CreatureSpawnDirector : MonoBehaviour
    {
        public GameObject creaturePrefab;
        public Transform[] spawnPoints;
        [Min(1)] public int maxAlive = 1;
        [Min(0.5f)] public float spawnInterval = 30f;
        public bool spawnOnStart = true;
        public bool randomiseFirstSpawn;

        private readonly List<GameObject> alive = new List<GameObject>();

        private IEnumerator Start()
        {
            if (spawnOnStart)
            {
                if (randomiseFirstSpawn) yield return new WaitForSeconds(Random.Range(1f, spawnInterval));
                SpawnIfPossible();
            }

            while (enabled)
            {
                yield return new WaitForSeconds(spawnInterval);
                SpawnIfPossible();
            }
        }

        public void SpawnIfPossible()
        {
            alive.RemoveAll(item => item == null);
            if (creaturePrefab == null || spawnPoints == null || spawnPoints.Length == 0 || alive.Count >= maxAlive) return;

            Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];
            if (point == null) return;

            Vector3 position = point.position;
            if (NavMesh.SamplePosition(position, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                position = hit.position;

            GameObject creature = Instantiate(creaturePrefab, position, point.rotation);
            alive.Add(creature);
        }
    }
}