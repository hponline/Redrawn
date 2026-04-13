using System;
using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    public event Action OnTimerFinished;
    public event Action<float> OnTick;

    float duration;
    float remaining;
    bool isRunning;


    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (!isRunning) return;

        remaining -= Time.deltaTime;
        OnTick?.Invoke(remaining);

        if (remaining <= 0)
        {
            remaining = 0;
            isRunning = false;
            OnTimerFinished?.Invoke();
        }
    }

    public void StartTimer(float minutes)
    {
        duration = minutes * 60f;
        remaining = duration;
        isRunning = true;
    }

    public void ResetTimer()
    {
        isRunning = false;
        remaining = duration;
    }

    public void Pause() => isRunning = false;
    public void Resume() => isRunning = true;

    public float GetRemaining() => remaining; 
    public float GetRemainingMinutes() => remaining / 60f; 
    public bool IsRunning() => isRunning;

}
