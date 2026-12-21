using System;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private Transform lookAtTarget;
    
    private void Update()
    {
        var horizontal = Input.GetAxisRaw("Horizontal") * Time.deltaTime * movementSpeed;
        var vertical = Input.GetAxisRaw("Vertical") * Time.deltaTime * movementSpeed;
        
        transform.Translate(new Vector3(horizontal, 0, vertical), Space.Self);
        transform.LookAt(lookAtTarget, transform.up);
    }
}
