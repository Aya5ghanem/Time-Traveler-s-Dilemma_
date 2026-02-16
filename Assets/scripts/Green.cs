using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Green : MonoBehaviour
{

    void FixedUpdate()
    {

        if (TimeManager.Instance.CurrentState != TimeState.Rewinding)
        {
            float multiplier = TimeManager.Instance.GetTimeMultiplier();
            GetComponent<Rigidbody>().AddForce(Vector3.forward * 600f*multiplier*Time.deltaTime);
        }
      
    }




}
