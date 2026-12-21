using System;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime;
    
    private Vector3 _velocity = Vector3.zero;
    private bool _locked = true;

    public void Lock()
    {
        _locked = true;
    }

    public void Unlock()
    {
        _locked = false;
    }

    private void Update()
    {
        if (_locked) return;
        transform.position = Vector3.SmoothDamp(transform.position, target.position, ref _velocity, smoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, smoothTime);
    }
}
