using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeBody : MonoBehaviour
{
    public float recordTime = 5f;

    private List<ObjectState> history = new List<ObjectState>();
    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Update()
    {
        Debug.Log(history.Count);

    }
    private void FixedUpdate()
    {
        switch (TimeManager.Instance.CurrentState)
        {
            case TimeState.Normal:
                Record();
                break;

            case TimeState.Rewinding:
                Rewind();
                break;

            case TimeState.FastForward:
                FastForward();
                break;

            case TimeState.Paused:
                break;
        }
    }

    void Record()
    {
        if (history.Count > Mathf.Round(recordTime / Time.fixedDeltaTime))
            history.RemoveAt(history.Count - 1);

        history.Insert(0, new ObjectState(
            transform.position,
            transform.rotation,
            transform.localScale,
            rb ? rb.velocity : Vector3.zero
        ));
    }

    void Rewind()
    {
        if (history.Count > 0)
        {
            ObjectState state = history[0];

            transform.position = state.position;
            transform.rotation = state.rotation;
            transform.localScale = state.scale;

            if (rb)
                rb.velocity = state.velocity;

            history.RemoveAt(0);
        }
    }

    void FastForward()
    {
        if (rb)
            rb.velocity *= TimeManager.Instance.fastForwardMultiplier;
    }
}
