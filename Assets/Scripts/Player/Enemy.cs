using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform moveToTarget;
    [SerializeField] private float movementSpeed;
    [SerializeField] private float randomHorizontalCycleSpeed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private Vector2 minMaxTargetDistance;
    [SerializeField] private Collider area;

    private float _randomHorizontal;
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
        
        var positionDiff = transform.position - moveToTarget.position;
        var absDiff = new Vector3(Mathf.Abs(positionDiff.x), Mathf.Abs(positionDiff.y), Mathf.Abs(positionDiff.z)).magnitude;

        var nearPlayer = absDiff < minMaxTargetDistance.x ? -1 : absDiff > minMaxTargetDistance.y ? 1 : 0;
        var vertical = nearPlayer * movementSpeed * Time.deltaTime;

        if (Time.time % randomHorizontalCycleSpeed < 0.1f)
        {
            _randomHorizontal = Mathf.Round(Random.value * 2 - 1) * (movementSpeed * 0.6f) * Time.deltaTime;
        }
        
        transform.Translate(new Vector3(_randomHorizontal, 0, vertical), Space.Self);
        transform.LookAt(moveToTarget);
                
        // clamp pos
        var clampedX = Mathf.Clamp(transform.position.x, area.bounds.min.x, area.bounds.max.x);
        var clampedZ = Mathf.Clamp(transform.position.z, area.bounds.min.z, area.bounds.max.z);
        transform.position = new Vector3(clampedX, transform.position.y, clampedZ);
    }
}
