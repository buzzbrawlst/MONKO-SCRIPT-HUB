using UnityEngine;

/// <summary>Moves a platform between two scene transforms. Assign the platform as the moving object.</summary>
public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField, Min(0.01f)] private float speed = 2f;
    [SerializeField] private bool startAtB;
    [SerializeField] private bool moveOnStart = true;
    private bool moving;
    private bool towardB;

    private void Start()
    {
        if (pointA == null || pointB == null) { enabled = false; return; }
        towardB = !startAtB;
        transform.position = startAtB ? pointB.position : pointA.position;
        moving = moveOnStart;
    }

    private void Update()
    {
        if (!moving || pointA == null || pointB == null) return;
        Transform target = towardB ? pointB : pointA;
        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
        if ((transform.position - target.position).sqrMagnitude < 0.0001f)
            towardB = !towardB;
    }

    public void StartMoving() => moving = true;
    public void StopMoving() => moving = false;
    public void ToggleMovement() => moving = !moving;
    public void SetMoving(bool value) => moving = value;
}