using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed;
    private Transform _transform;
    private Vector3 _direction;

    public void Init(Vector2 direction)
    {
        _transform = GetComponent<Transform>();

        _direction = direction;

        StartCoroutine(DestroyRoutine());
    }
    private void Update()
    {
        _transform.position += _direction * _speed * Time.deltaTime;
    }
    private void CheckCollisions()
    {
        var hit = Physics2D.OverlapCircle(_transform.position, 0.4f);
        if (hit == null) return;

        Destroy(gameObject);
    }
    private IEnumerator DestroyRoutine()
    {
        yield return new WaitForSeconds(2);
        Destroy(gameObject);
    }
}