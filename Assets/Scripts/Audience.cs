using UnityEngine;
using Random = UnityEngine.Random;

public class Audience : MonoBehaviour
{
    private float _offset;
    private Vector3 _basePos;
    private float _scale = 0.3f;
    private float _speed = 2.5f;

    private void Start()
    {
        _offset = Random.Range(0, 1000);
        _basePos = transform.position;
    }

    private void Update()
    {
        transform.position = _basePos + new Vector3(0, Mathf.Sin((Time.time * _speed) + _offset) * _scale, 0);
    }
}