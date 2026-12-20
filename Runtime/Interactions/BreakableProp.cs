using UnityEngine;
using UnityEngine.Events;

/// <summary>Health-based prop that swaps to optional fragments when broken.</summary>
public class BreakableProp : MonoBehaviour
{
    [SerializeField, Min(1)] private int hitPoints = 3;
    [SerializeField] private GameObject intactVisual;
    [SerializeField] private GameObject[] fragmentPrefabs;
    [SerializeField] private Transform fragmentSpawnPoint;
    [SerializeField] private float fragmentImpulse = 2f;
    [SerializeField] private float fragmentLifetime = 8f;
    [SerializeField] private UnityEvent onDamaged;
    [SerializeField] private UnityEvent onBroken;
    public int CurrentHitPoints { get; private set; }

    private void Awake() => CurrentHitPoints = Mathf.Max(1, hitPoints);

    public void Damage(int amount = 1)
    {
        if (CurrentHitPoints <= 0 || amount <= 0) return;
        CurrentHitPoints = Mathf.Max(0, CurrentHitPoints - amount);
        if (CurrentHitPoints > 0) onDamaged?.Invoke();
        else Break();
    }

    private void Break()
    {
        Vector3 origin = fragmentSpawnPoint != null ? fragmentSpawnPoint.position : transform.position;
        if (intactVisual != null) intactVisual.SetActive(false);
        foreach (GameObject prefab in fragmentPrefabs)
        {
            if (prefab == null) continue;
            GameObject fragment = Instantiate(prefab, origin, prefab.transform.rotation);
            if (fragmentLifetime > 0f) Destroy(fragment, fragmentLifetime);
            Rigidbody[] bodies = fragment.GetComponentsInChildren<Rigidbody>();
            foreach (Rigidbody body in bodies)
                body.AddExplosionForce(fragmentImpulse, origin, 2f, 0.2f, ForceMode.Impulse);
        }
        onBroken?.Invoke();
        enabled = false;
    }
}