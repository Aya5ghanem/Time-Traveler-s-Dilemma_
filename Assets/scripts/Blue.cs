using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Blue : MonoBehaviour
{


    public float speed = 2f;

    void Update()
    {
        if (TimeManager.Instance.CurrentState != TimeState.Rewinding)
        {
            float multiplier = TimeManager.Instance.GetTimeMultiplier();
            transform.Translate(Vector3.right * speed * multiplier * Time.deltaTime);
        }
    }
}
