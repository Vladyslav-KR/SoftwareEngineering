

using UnityEngine;
using System;

public class ObserverComparison : MonoBehaviour
{
    private int receivedValue;
    private event Action<int> OnTestEvent;

    void Start()
    {
        const int iterations = 1000000;

        OnTestEvent += HandleUpdate;

        // Прямий виклик методу
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        for (int i = 0; i < iterations; i++)
        {
            HandleUpdate(i);
        }

        stopwatch.Stop();
        long directTime = stopwatch.ElapsedTicks;

        // Виклик через подію
        stopwatch.Restart();

        for (int i = 0; i < iterations; i++)
        {
            OnTestEvent?.Invoke(i);
        }

        stopwatch.Stop();
        long eventTime = stopwatch.ElapsedTicks;

        UnityEngine.Debug.Log("Direct call time: " + directTime + " ticks");
        UnityEngine.Debug.Log("Event call time: " + eventTime + " ticks");

        OnTestEvent -= HandleUpdate;
    }

    void HandleUpdate(int value)
    {
        receivedValue = value;
    }
}

