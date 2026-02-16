using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Red : MonoBehaviour
{
  
    
        public float speed = 2f;
    private float timer = 0f;

    void Update()
    {
        if (TimeManager.Instance.CurrentState != TimeState.Rewinding)
        {
            float multiplier = TimeManager.Instance.GetTimeMultiplier();

            timer += Time.deltaTime * speed * multiplier;

            float scale = Mathf.PingPong(timer, 1f) + 1f;
            transform.localScale = Vector3.one * scale;
        }
    }
}

