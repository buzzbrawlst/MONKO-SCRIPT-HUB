using UnityEngine;
using UnityEngine.Events;

/// <summary>Unlocks when the entering player has the configured key.</summary>
[RequireComponent(typeof(Collider))]
public class KeyLock : MonoBehaviour
{
    [SerializeField] private string requiredKeyId = "Blue";
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool consumeKey = true;
    [SerializeField] private PhysicsDoor door;
    [SerializeField] private UnityEvent onUnlocked;
    [SerializeField] private UnityEvent onDenied;
    public bool IsUnlocked { get; private set; }

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (IsUnlocked || !other.CompareTag(playerTag)) return;
        KeyInventory inventory = other.GetComponentInParent<KeyInventory>();
        if (inventory == null || !inventory.HasKey(requiredKeyId))
        {
            onDenied?.Invoke();
            return;
        }
        if (consumeKey) inventory.ConsumeKey(requiredKeyId);
        IsUnlocked = true;
        if (door != null) door.SetOpen(true);
        onUnlocked?.Invoke();
    }
}