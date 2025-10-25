using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class Player : MonoBehaviour
{
    public static Player Instance;
    public InputHandler InputHandler => _input;
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private Gun _gun;
    [SerializeField] private Cursor _cursor;
    [SerializeField] private Transform _aim;
    [SerializeField] private Transform _hand;
    private InputHandler _input;

    private Transform _transform;
    private Transform _root;
    private Animator _animator;

    private Camera _camera;

    private Vector3 _movementDirection;

    private Vector3 _originHandPosition;
    private Vector3 _originAimPosition;

    [Inject]
    public void Construct(InputHandler input)
    {
        _input = input;

        _input.Actions.Player.Attack.started += Shoot;
    }

    private void Shoot(InputAction.CallbackContext context)
    {
        if (_gun.IsRecharging) return;
        _gun.Shoot();
        StartCoroutine(KnowbackRoutine());
        StartCoroutine(RechargeRoutine());
    }

    private void Awake()
    {
        Instance = this;
        _transform = GetComponent<Transform>();
        _root = _transform.GetChild(0);
        _animator = GetComponent<Animator>();
        _originHandPosition = _hand.localPosition;
        _originAimPosition = _aim.localPosition;
        _camera = Camera.main;
    }
    private void Update()
    {
        Move();
        Aiming();
    }
    private void OnDisable()
    {
        _input.Actions.Player.Attack.started -= Shoot;
    }
    private void Move()
    {
        _movementDirection = _input.GetDirection();
        _transform.position += _movementDirection * _movementSpeed * Time.deltaTime;
        _animator.SetBool("IsMove", _movementDirection.sqrMagnitude > 0.01f);
    }
    private void FLip(float x)
    {
        _root.localScale = new Vector3(Mathf.Sign(x), 1, 1);
    }
    private IEnumerator RechargeRoutine()
    {
        var origin = _originHandPosition;
        var destination = new Vector3(_hand.localPosition.x - 0.1f, _hand.localPosition.y, _hand.localPosition.z);
        for (var i = 0f; i < 1; i += 4 * Time.deltaTime)
        {
            _hand.localPosition = Vector3.LerpUnclamped(origin, destination, i * i);
            yield return null;
        }
        origin = _hand.localPosition;
        destination = _originHandPosition;
        for (var i = 0f; i < 1; i += 4 * Time.deltaTime)
        {
            _hand.localPosition = Vector3.LerpUnclamped(origin, destination, i * i);
            yield return null;
        }
    }
    private IEnumerator KnowbackRoutine()
    {
        var origin = _originAimPosition;
        var destination = _originAimPosition - _aim.transform.right * 0.15f;
        for (var i = 0f; i < 1; i += 5 * Time.deltaTime)
        {
            _aim.localPosition = Vector3.LerpUnclamped(origin, destination, i * i);
            yield return null;
        }
        origin = _aim.localPosition;
        destination = _originAimPosition;
        for (var i = 0f; i < 1; i += 5 * Time.deltaTime)
        {
            _aim.localPosition = Vector3.LerpUnclamped(origin, destination, i * i);
            yield return null;
        }
        
    }
    private void Aiming()
    {
        var worldPosition = _camera.ScreenToWorldPoint(_cursor.ScreenPosition);

        var delta = worldPosition - _transform.position;

        var z = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        _aim.localRotation = Quaternion.Euler(0, 0, z);

        FLip(Mathf.Sign(delta.x));
    }
}
