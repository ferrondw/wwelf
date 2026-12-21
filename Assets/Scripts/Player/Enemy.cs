using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform moveToTarget;
    [SerializeField] private float movementSpeed;
    [SerializeField] private float turnSpeed;

    private void Update()
    {
        var horizontal = Input.GetAxisRaw("Horizontal") * Time.deltaTime * movementSpeed;
        var vertical = Input.GetAxisRaw("Vertical") * Time.deltaTime * movementSpeed;
        
        transform.Translate(new Vector3(0, 0, vertical), Space.Self);
        transform.LookAt(lookAtTarget, transform.up);
    }
}
