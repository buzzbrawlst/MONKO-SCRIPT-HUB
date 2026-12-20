using UnityEngine;
using UnityEngine.Events;

/// <summary>Simple local time trial. Connect start/finish trigger objects to BeginCourse and FinishCourse.</summary>
public class TimedCourseManager : MonoBehaviour
{
    [SerializeField] private UnityEvent<float> onCourseFinished;
    [SerializeField] private UnityEvent onCourseStarted;
    private float startTime;
    public bool IsRunning { get; private set; }
    public float ElapsedTime => IsRunning ? Time.time - startTime : 0f;

    public void BeginCourse()
    {
        startTime = Time.time;
        IsRunning = true;
        onCourseStarted?.Invoke();
    }

    public void FinishCourse()
    {
        if (!IsRunning) return;
        float result = Time.time - startTime;
        IsRunning = false;
        onCourseFinished?.Invoke(result);
    }

    public void ResetCourse() => IsRunning = false;
}