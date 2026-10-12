using System;
using UnityEngine;
public class DayNightManager : MonoBehaviour
{
    public static event Action OnNightStarted, OnDayStarted;
    [Header("Time Settings")]
    [Range(0, 24)] public float currentTime = 8f;
    public float timeMultiplier = 1f;
    private bool isCurrentlyNight = false;
    void Update()
    {
        currentTime += Time.deltaTime * timeMultiplier;
        if (currentTime >= 24f) currentTime = 0f;
        CheckTimeTransitions();
    }
    private void CheckTimeTransitions()
    {
        bool shouldBeNight = currentTime >= 18f || currentTime < 6f;
        if (shouldBeNight && !isCurrentlyNight)
        {
            isCurrentlyNight = true;
            OnNightStarted?.Invoke();
        }
        else if (!shouldBeNight && isCurrentlyNight)
        {
            isCurrentlyNight = false;
            OnDayStarted?.Invoke();
        }
    }
}