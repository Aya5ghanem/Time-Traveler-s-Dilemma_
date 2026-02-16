using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TimeState;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance;

    public TimeState CurrentState = TimeState.Normal;

    public float fastForwardMultiplier = 2f;

    private void Awake()
    {
        Instance = this;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            CurrentState = TimeState.Rewinding;

        if (Input.GetKeyUp(KeyCode.R))
            CurrentState = TimeState.Normal;

        if (Input.GetKeyDown(KeyCode.F))
            CurrentState = TimeState.FastForward;

        if (Input.GetKeyUp(KeyCode.F))
            CurrentState = TimeState.Normal;

        if (Input.GetKeyDown(KeyCode.Space))
            TogglePause();
    }

    void TogglePause()
    {
        if (CurrentState == TimeState.Paused)
            CurrentState = TimeState.Normal;
        else
            CurrentState = TimeState.Paused;
    }

    public float GetTimeMultiplier()
    {
        switch (CurrentState)
        {
            case TimeState.FastForward:
                return 3f;

            case TimeState.Rewinding:
                return 0f;

            case TimeState.Paused:
                return 0f;

            default:
                return 1f;
        }
    }

}

