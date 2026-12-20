using UnityEngine;
using UnityEngine.Events;

/// <summary>Moves an elevator between configured floor transforms.</summary>
public class ElevatorController : MonoBehaviour
{
    [SerializeField] private Transform platform;
    [SerializeField] private Transform[] floors;
    [SerializeField, Min(0.01f)] private float speed = 2f;
    [SerializeField] private bool startAtFirstFloor = true;
    [SerializeField] private UnityEvent<int> onFloorReached;
    private int targetFloor;
    private bool travelling;
    public int CurrentFloor { get; private set; } = -1;

    private void Start()
    {
        if (platform == null || floors == null || floors.Length == 0) { enabled = false; return; }
        if (startAtFirstFloor)
        {
            platform.position = floors[0].position;
            CurrentFloor = 0;
        }
    }

    private void Update()
    {
        if (!travelling || platform == null) return;
        Transform target = floors[targetFloor];
        platform.position = Vector3.MoveTowards(platform.position, target.position, speed * Time.deltaTime);
        if ((platform.position - target.position).sqrMagnitude > 0.0001f) return;
        platform.position = target.position;
        travelling = false;
        CurrentFloor = targetFloor;
        onFloorReached?.Invoke(CurrentFloor);
    }

    public void GoToFloor(int floorIndex)
    {
        if (floors == null || floorIndex < 0 || floorIndex >= floors.Length || floors[floorIndex] == null) return;
        targetFloor = floorIndex;
        travelling = true;
    }

    public void StopElevator() => travelling = false;
}