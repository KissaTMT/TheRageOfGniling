using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;
using Zenject;

public class Cursor : MonoBehaviour
{
    public const float SENSITIVITY = 128f;
    public Vector2 ScreenPosition => _cashedPosition;

    [SerializeField] private float _rotationSpeed;

    private Canvas _canvas;
    private Camera _cameraMain;
    private RectTransform _canvasRectTransform;
    private RectTransform _rectTransform;

    private InputHandler _input;

    private Vector2 _cashedPosition;
    private Vector2 _delta;

    [Inject]
    public void Construct(InputHandler input)
    {
        _input = input;
    }
    private void Awake()
    {
        _cameraMain = Camera.main;
        _canvas = GetComponentInParent<Canvas>();
        _rectTransform = GetComponent<RectTransform>();
        _canvasRectTransform = _canvas.GetComponent<RectTransform>();

        _cashedPosition = new Vector2(Screen.width / 2, Screen.height / 2);

        UpdateCursorPosition(Vector2.zero);
    }
    private void Update()
    {
        Aim();
        _rectTransform.Rotate(0, 0, -_rotationSpeed * Time.deltaTime);
    }
    private void Aim()
    {
        var delta = _input.GetLook();
        UpdateCursorPosition(delta);
    }

    private void UpdateCursorPosition(Vector2 delta)
    {
        _cashedPosition.x += delta.x * Time.deltaTime * SENSITIVITY;
        _cashedPosition.y += delta.y * Time.deltaTime * SENSITIVITY;

        _cashedPosition.x = Mathf.Clamp(_cashedPosition.x, 0, Screen.width);
        _cashedPosition.y = Mathf.Clamp(_cashedPosition.y, 0, Screen.height);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvasRectTransform,
            _cashedPosition,
            _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _cameraMain,
            out var anchoredPosition
        );

        _rectTransform.anchoredPosition = anchoredPosition;
    }
}