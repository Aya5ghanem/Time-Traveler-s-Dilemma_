using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public struct ObjectState
{
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
    public Vector3 velocity;

    public ObjectState(Vector3 pos, Quaternion rot, Vector3 scl, Vector3 vel)
    {
        position = pos;
        rotation = rot;
        scale = scl;
        velocity = vel;
    }
}