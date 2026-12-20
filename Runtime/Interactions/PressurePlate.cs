using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Activates while one or more allowed colliders overlap the plate trigger.</summary>
[RequireComponent(typeof(Collider))]
public class PressurePlate : MonoBehaviour
{
    [SerializeField] private string requiredTag = "Player";
    [SerializeField] private bool acceptAnyCollider;
    [SerializeField] private UnityEvent onPressed;
    [SerializeField] private UnityEvent onReleased;
    private readonly HashSet<Collider> occupants = new HashSet<Collider>();
    public bool IsPressed => occupants.Count > 0;

    private void Reset() => GetComponent<Collider>().isTrigger = true;

    private void OnTriggerEnter(Collider other)
    {
        if (!acceptAnyCollider && !other.CompareTag(requiredTag)) return;
        bool wasPressed = IsPressed;
        occupants.Add(other);
        if (!wasPressed && IsPressed) onPressed?.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        bool wasPressed = IsPressed;
        occupants.Remove(other);
        if (wasPressed && !IsPressed) onReleased?.Invoke();
    }

    private void OnDisable()
    {
        bool wasPressed = IsPressed;
        occupants.Clear();
        if (wasPressed) onReleased?.Invoke();
    }
}