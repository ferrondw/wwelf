using System;
using UnityEngine;
using UnityEngine.UI;
using Yakanashe.Yautl;

public class Player : MonoBehaviour
{
    [SerializeField] private float movementSpeed;
    [SerializeField] private Transform lookAtTarget;
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private Collider area;
    [SerializeField] private int maxHealth = 8;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private Postmatch postMatch;
    [SerializeField] private CameraFollow follow;

    private bool _locked = true;
    private int _health;
    private bool _stunned;

    public void Lock()
    {
        _locked = true;
        transform.position = new Vector3(3, transform.position.y, -3);
    }

    public void Unlock()
    {
        _locked = false;
    }

    public void ResetHealth()
    {
        _health = maxHealth;
        healthSlider.value = (float)_health / (float)maxHealth;
    }

    public void SetTarget(GameObject target)
    {
        lookAtTarget = target.transform;
    }

    private void Start()
    {
        _health = maxHealth;
    }

    private void Update()
    {
        if (_locked) return;

        var horizontal = Input.GetAxisRaw("Horizontal") * Time.deltaTime * movementSpeed;
        var vertical = Input.GetAxisRaw("Vertical") * Time.deltaTime * movementSpeed;
        if (Vector3.Distance(transform.position, lookAtTarget.position) < 1f && vertical > 0) vertical = 0;

        if (!_stunned)
        {
            transform.Translate(new Vector3(horizontal, 0, vertical), Space.Self);
            transform.LookAt(lookAtTarget, transform.up);
        }

        if (Input.GetKeyDown(KeyCode.I))
        {
            LeftPunch();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            RightPunch();
        }

        // clamp pos
        var clampedX = Mathf.Clamp(transform.position.x, area.bounds.min.x, area.bounds.max.x);
        var clampedZ = Mathf.Clamp(transform.position.z, area.bounds.min.z, area.bounds.max.z);
        transform.position = new Vector3(clampedX, transform.position.y, clampedZ);
    }

    public void Hit()
    {
        _health--;
        healthSlider.value = (float)_health / (float)maxHealth;

        if (_health == 0)
        {
            postMatch.OnGameEnd(false);
        }
    }

    public void Push()
    {
        if (_stunned) return;
        follow.SetTarget(1);
        var dir = -transform.forward;
        _stunned = true;
        transform.EulerRotateTo(new Vector3(0, 3000, 0), 2, EaseType.Linear);
        transform.MoveTo(transform.position + dir * 4, 2, EaseType.OutQuad).OnComplete(() =>
        {
            _stunned = false;
            follow.SetTarget(2);
        });
    }

    public void LeftPunch()
    {
        TweenRunner.Instance.KillAllFrom(leftArm);
        leftArm.localPosition = new Vector3(-0.43f, 0.58f, 0.7f);
        var tween = new Tween<Vector3>(leftArm, () => leftArm.localPosition, value => leftArm.localPosition = value,
            new Vector3(-0.43f, 0.58f, 0.32f), 0.3f, EaseType.OutQuad, Vector3.Lerp);
        TweenRunner.Instance.Run(tween);
        if (Vector3.Distance(transform.position, lookAtTarget.position) < 1.8f)
        {
            lookAtTarget.GetComponent<Enemy>().Hit();
        }
    }

    public void RightPunch()
    {
        TweenRunner.Instance.KillAllFrom(rightArm);
        rightArm.localPosition = new Vector3(0.43f, 0.58f, 0.7f);
        var tween = new Tween<Vector3>(rightArm, () => rightArm.localPosition, value => rightArm.localPosition = value,
            new Vector3(0.43f, 0.58f, 0.32f), 0.3f, EaseType.OutQuad, Vector3.Lerp);
        TweenRunner.Instance.Run(tween);
        if (Vector3.Distance(transform.position, lookAtTarget.position) < 1.8f)
        {
            lookAtTarget.GetComponent<Enemy>().Hit();
        }
    }
}