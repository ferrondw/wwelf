using System;
using UnityEngine;
using Yakanashe.Yautl;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform[] targets;
    [SerializeField] private int currentTarget;
    [SerializeField] private float smoothTime;
    
    private Vector3 _velocity = Vector3.zero;
    private bool _locked;

    public void Lock()
    {
        _locked = true;
    }

    public void Unlock()
    {
        _locked = false;
    }

    public void SetTarget(int id)
    {
        currentTarget = id;
    }

    public void TweenIntro()
    {
        var cam = GetComponent<Camera>();
        var tween = new Tween<float>(transform, () => cam.fieldOfView, v => cam.fieldOfView = v, 70, 1f, EaseType.OutQuad, Mathf.Lerp);
        TweenRunner.Instance.Run(tween);
    }

    private void Update()
    {
        if (_locked) return;
        var target = targets[currentTarget];
        transform.position = Vector3.SmoothDamp(transform.position, target.position, ref _velocity, smoothTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, smoothTime);
    }
}
