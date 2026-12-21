using System;
using UnityEngine;
using Yakanashe.Yautl;

public class Player : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private Transform lookAtTarget;
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private Collider area;

    private bool _locked;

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
        
        var horizontal = Input.GetAxisRaw("Horizontal") * Time.deltaTime * movementSpeed;
        var vertical = Input.GetAxisRaw("Vertical") * Time.deltaTime * movementSpeed;
        
        transform.Translate(new Vector3(horizontal, 0, vertical), Space.Self);
        transform.LookAt(lookAtTarget, transform.up);

        if (Input.GetKeyDown(KeyCode.I))
        {
            TweenRunner.Instance.KillAllFrom(leftArm);
            leftArm.localPosition = new Vector3(-0.6f, 0.4f, 1f);
            var tween = new Tween<Vector3>(leftArm, () => leftArm.localPosition, value => leftArm.localPosition = value, new Vector3(-0.6f, 0.3f, 0.5f), 0.3f, EaseType.OutQuad, Vector3.Lerp);
            TweenRunner.Instance.Run(tween);
        }
        
        if (Input.GetKeyDown(KeyCode.P))
        {
            TweenRunner.Instance.KillAllFrom(rightArm);
            rightArm.localPosition = new Vector3(0.6f, 0.4f, 1f);
            var tween = new Tween<Vector3>(rightArm, () => rightArm.localPosition, value => rightArm.localPosition = value, new Vector3(0.6f, 0.3f, 0.5f), 0.3f, EaseType.OutQuad, Vector3.Lerp);
            TweenRunner.Instance.Run(tween);
        }
        
        // clamp pos
        var clampedX = Mathf.Clamp(transform.position.x, area.bounds.min.x, area.bounds.max.x);
        var clampedZ = Mathf.Clamp(transform.position.z, area.bounds.min.z, area.bounds.max.z);
        transform.position = new Vector3(clampedX, transform.position.y, clampedZ);
    }
}
