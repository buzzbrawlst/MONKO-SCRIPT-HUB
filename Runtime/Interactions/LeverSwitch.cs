using UnityEngine;
using UnityEngine.Events;

/// <summary>Toggleable switch. Call Toggle from a hand trigger, button, or UnityEvent.</summary>
public class LeverSwitch : MonoBehaviour
{
    [SerializeField] private Transform leverVisual;
    [SerializeField] private Vector3 offEuler = new Vector3(-25f, 0f, 0f);
    [SerializeField] private Vector3 onEuler = new Vector3(25f, 0f, 0f);
    [SerializeField] private float visualLerpSpeed = 12f;
    [SerializeField] private bool startsOn;
    [SerializeField] private UnityEvent onTurnedOn;
    [SerializeField] private UnityEvent onTurnedOff;
    public bool IsOn { get; private set; }
    private Quaternion targetRotation;

    private void Awake()
    {
        IsOn = startsOn;
        targetRotation = Quaternion.Euler(IsOn ? onEuler : offEuler);
        if (leverVisual != null) leverVisual.localRotation = targetRotation;
    }

    private void Update()
    {
        if (leverVisual != null)
            leverVisual.localRotation = Quaternion.Slerp(leverVisual.localRotation, targetRotation, Time.deltaTime * visualLerpSpeed);
    }

    public void Toggle()
    {
        IsOn = !IsOn;
        targetRotation = Quaternion.Euler(IsOn ? onEuler : offEuler);
        if (IsOn) onTurnedOn?.Invoke(); else onTurnedOff?.Invoke();
    }

    public void TurnOn() { if (!IsOn) Toggle(); }
    public void TurnOff() { if (IsOn) Toggle(); }
}