using System;
using UnityEngine;
using UnityEngine.UI;
using Yakanashe.Yautl;
using Random = UnityEngine.Random;

public class Enemy : MonoBehaviour
{
    [SerializeField] private Transform moveToTarget;
    [SerializeField] private float movementSpeed;
    [SerializeField] private float randomHorizontalCycleSpeed;
    [SerializeField] private float turnSpeed;
    [SerializeField] private Vector2 minMaxTargetDistance;
    [SerializeField] private float hitDistance;
    [SerializeField] private Collider area;
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private int maxHealth = 8;
    [SerializeField] private float sideStepSpeed = 0.7f;
    [SerializeField] private float lungeSpeed = 0.6f;
    [SerializeField] private float lungeChance = 0.5f;
    [SerializeField] private float hitChance = 0.6f;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private float hitCooldown;
    [SerializeField] private Postmatch postMatch;
    [SerializeField] private int opponentId;
    [SerializeField] private AudioSource hitSource;

    private float _randomHorizontal;
    private float _randomVertical;
    private bool _locked = true;
    private int _health;
    private float _lastHit;

    public void Lock()
    {
        _locked = true;
        transform.position = new Vector3(-3, transform.position.y, 3);
    }

    public void Unlock()
    {
        _locked = false;
    }

    private void Start()
    {
        _health = maxHealth;
    }

    public void ResetHealth()
    {
        _health = maxHealth;
        healthSlider.value = (float)_health / (float)maxHealth;
    }

    private void Update()
    {
        if (_locked) return;

        var distance = Vector3.Distance(transform.position, moveToTarget.position);

        if (Time.time % 0.5f < 0.1f)
        {
            _randomVertical = Random.value > lungeChance ? lungeSpeed : -lungeSpeed;
        }

        var nearPlayer = distance < minMaxTargetDistance.x ? -1 :
            distance > minMaxTargetDistance.y ? 1 : _randomVertical;
        var vertical = nearPlayer * movementSpeed * Time.deltaTime;

        if (Time.time % randomHorizontalCycleSpeed < 0.1f)
        {
            _randomHorizontal = Mathf.Round(Random.value * 2 - 1) * sideStepSpeed * Time.deltaTime;
        }

        transform.Translate(new Vector3(_randomHorizontal, 0, vertical), Space.Self);
        transform.LookAt(moveToTarget);

        if (distance < 1.2f)
        {
            moveToTarget.GetComponent<Player>().Push();
        }

        if (distance > minMaxTargetDistance.x && distance < hitDistance && Time.time - _lastHit > hitCooldown)
        {
            _lastHit = Time.time;
            if (Random.value < hitChance)
            {
                hitSource.Play();
                if (Random.value > 0.5f)
                {
                    LeftPunch();
                }
                else
                {
                    RightPunch();
                }
            }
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
            postMatch.OnGameEnd(true);
        }
    }

    public void LeftPunch()
    {
        TweenRunner.Instance.KillAllFrom(leftArm);
        leftArm.localPosition = new Vector3(0.3f, 0.5f, 0.8f);
        var tween = new Tween<Vector3>(leftArm, () => leftArm.localPosition, value => leftArm.localPosition = value,
            new Vector3(0.3f, 0.5f, 0.3f), 0.3f, EaseType.OutQuad, Vector3.Lerp);
        TweenRunner.Instance.Run(tween);
        moveToTarget.GetComponent<Player>().Hit();
    }

    public void RightPunch()
    {
        TweenRunner.Instance.KillAllFrom(rightArm);
        rightArm.localPosition = new Vector3(-0.3f, 0.5f, 0.8f);
        var tween = new Tween<Vector3>(rightArm, () => rightArm.localPosition, value => rightArm.localPosition = value,
            new Vector3(-0.3f, 0.5f, 0.3f), 0.3f, EaseType.OutQuad, Vector3.Lerp);
        TweenRunner.Instance.Run(tween);
        moveToTarget.GetComponent<Player>().Hit();
    }
}