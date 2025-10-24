using UnityEngine;
using Zenject;

public class Player : MonoBehaviour
{
    public static Player Instance;
    public InputHandler InputHandler => _input;
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _movementSpeed;
    [SerializeField] private Cursor _cursor;
    [SerializeField] private Transform _aim;
    private InputHandler _input;

    private Transform _transform;
    private Transform _root;
    private Animator _animator;

    private Camera _camera;

    private Vector3 _movementDirection;

    [Inject]
    public void Construct(InputHandler input)
    {
        _input = input;
    }
    private void Awake()
    {
        Instance = this;
        _transform = GetComponent<Transform>();
        _root = _transform.GetChild(0);
        _animator = GetComponent<Animator>();
        _camera = Camera.main;
    }
    private void Update()
    {
        Move();
        Aiming();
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
    private void Aiming()
    {
        var worldPosition = _camera.ScreenToWorldPoint(_cursor.ScreenPosition);

        var delta = worldPosition - _transform.position;

        var z = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        _aim.localRotation = Quaternion.Euler(0, 0, z);

        FLip(Mathf.Sign(delta.x));
    }
}
