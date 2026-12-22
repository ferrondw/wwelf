using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpinSpinSpin : MonoBehaviour
{
    public float RotateSpeed = 10;
    
    private void Update()
    {
        transform.Rotate(new Vector3(0, 0, RotateSpeed * Time.deltaTime));
    }
}
