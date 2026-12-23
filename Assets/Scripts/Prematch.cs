using System;
using UnityEngine;
using UnityEngine.Events;

public class Prematch : MonoBehaviour
{
    public AudioSource Source;
    public AudioClip BellRing;
    public CameraFollow CameraFollow;
    public UnityEvent OnMatchStart;

    private float _startEnter;
    private bool _locked = true;

    public void Enter()
    {
        _startEnter = Time.time;
        _locked = false;
    }

    private void Update()
    {
        if (!(Time.time - _startEnter > 7.8f) || _locked) return;
        
        _locked = true;
        Source.PlayOneShot(BellRing);
        CameraFollow.SetTarget(2);
        OnMatchStart?.Invoke();
    }
}
