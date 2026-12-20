using UnityEngine;
using UnityEngine.Events;

/// <summary>Collects a key for the KeyInventory on the entering player.</summary>
[RequireComponent(typeof(Collider))]
public class KeyPickup : MonoBehaviour
{
    [SerializeField] private string keyId = "Blue";
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private bool destroyOnPickup = true;
    [SerializeField] private UnityEvent onCollected;

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        KeyInventory inventory = other.GetComponentInParent<KeyInventory>();
        if (inventory == null || !inventory.AddKey(keyId)) return;
        onCollected?.Invoke();
        if (destroyOnPickup) Destroy(gameObject);
        else gameObject.SetActive(false);
    }
}