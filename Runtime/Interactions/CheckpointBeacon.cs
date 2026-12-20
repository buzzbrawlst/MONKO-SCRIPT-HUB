using UnityEngine;
using UnityEngine.Events;

/// <summary>Stores a local checkpoint transform. Respawn systems can read CurrentCheckpoint.</summary>
[RequireComponent(typeof(Collider))]
public class CheckpointBeacon : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private UnityEvent onActivated;
    public static Transform CurrentCheckpoint { get; private set; }

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        Transform point = respawnPoint != null ? respawnPoint : transform;
        if (CurrentCheckpoint == point) return;
        CurrentCheckpoint = point;
        onActivated?.Invoke();
    }

    public static void ClearCheckpoint() => CurrentCheckpoint = null;
}