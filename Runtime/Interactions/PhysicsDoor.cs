using System.Collections;
using UnityEngine;
using UnityEngine.Events;

/// <summary>Simple hinge-style door. Call ToggleDoor from a hand trigger or button.</summary>
public class PhysicsDoor : MonoBehaviour
{
    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float moveDuration = 0.45f;
    [SerializeField] private bool startsOpen;
    [SerializeField] private UnityEvent onOpened;
    [SerializeField] private UnityEvent onClosed;
    private Quaternion closedRotation;
    private Quaternion openRotation;
    private Coroutine motion;
    public bool IsOpen { get; private set; }

    private void Awake()
    {
        if (hinge == null) hinge = transform;
        closedRotation = hinge.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
        IsOpen = startsOpen;
        hinge.localRotation = IsOpen ? openRotation : closedRotation;
    }

    public void ToggleDoor() => SetOpen(!IsOpen);

    public void SetOpen(bool open)
    {
        if (IsOpen == open) return;
        IsOpen = open;
        if (motion != null) StopCoroutine(motion);
        motion = StartCoroutine(AnimateDoor(open ? openRotation : closedRotation));
        if (open) onOpened?.Invoke(); else onClosed?.Invoke();
    }

    private IEnumerator AnimateDoor(Quaternion target)
    {
        Quaternion from = hinge.localRotation;
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, moveDuration);
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            hinge.localRotation = Quaternion.Slerp(from, target, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }
        hinge.localRotation = target;
        motion = null;
    }
}