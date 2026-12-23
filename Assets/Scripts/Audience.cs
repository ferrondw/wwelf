using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class Audience : MonoBehaviour
{
    public float scale = 0.7f;
    public float speed = 2f;

    private float _offset;
    private Vector3 _basePos;

    private void Start()
    {
        _offset = Random.Range(0, 1000);
        _basePos = transform.position;
    }

    private void Update()
    {
        transform.position = _basePos + new Vector3(0, Mathf.Sin(Time.time * speed) * scale, 0);
    }
}