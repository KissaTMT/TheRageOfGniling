using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : IDisposable
{
    public InputActions Actions => _actions;
    private InputActions _actions;
    public InputHandler()
    {
        _actions = new InputActions();
        _actions.Enable();
    }

    public void Dispose()
    {

        _actions.Disable();
        _actions.Dispose();
    }
    public Vector2 GetDirection() => _actions.Player.Move.ReadValue<Vector2>();
    public Vector2 GetLook() => _actions.Player.Look.ReadValue<Vector2>();
}
