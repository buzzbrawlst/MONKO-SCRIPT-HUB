using UnityEngine;
using UnityEngine.Events;

/// <summary>Collects on player overlap and reports an item ID and amount.</summary>
[RequireComponent(typeof(Collider))]
public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string itemId = "Gem";
    [SerializeField, Min(1)] private int amount = 1;
    [SerializeField] private bool destroyOnCollect = true;
    [SerializeField] private UnityEvent<string, int> onCollected;
    private bool collected;

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag(playerTag)) return;
        collected = true;
        onCollected?.Invoke(itemId, amount);
        if (destroyOnCollect) Destroy(gameObject);
        else gameObject.SetActive(false);
    }
}