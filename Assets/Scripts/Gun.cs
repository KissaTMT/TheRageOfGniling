using System.Collections;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public bool IsRecharging => _isRecharging;
    [SerializeField] private Bullet _bullet;
    [SerializeField] private Transform _shootPoint;
    [SerializeField] private Transform _reloader;

    private Vector3 _originReloader;
    private Vector3 _activeReloader;

    private Transform _transform;
    private bool _isRecharging;
    public void Shoot()
    {
        if (_isRecharging) return;
        Instantiate(_bullet, _shootPoint.position, Quaternion.identity).Init(_transform.right);
        StartCoroutine(RechargeRoutine());
    }
    private void Awake()
    {
        _transform = GetComponent<Transform>();
        _originReloader = _reloader.localPosition;
        _activeReloader = new Vector3(0.15f, _reloader.localPosition.y, _reloader.localPosition.z);
    }
    private IEnumerator RechargeRoutine()
    {
        _isRecharging = true;
        var origin = _originReloader;
        var destination = _activeReloader;
        for (var i = 0f; i < 1; i += 4 * Time.deltaTime)
        {
            _reloader.localPosition = Vector3.LerpUnclamped(origin, destination, i * i);
            yield return null;
        }
        origin = _reloader.localPosition;
        destination = _originReloader;
        for (var i = 0f; i < 1; i += 4 * Time.deltaTime)
        {
            _reloader.localPosition = Vector3.LerpUnclamped(origin, destination, i * i);
            yield return null;
        }
        _isRecharging = false;
    }
}