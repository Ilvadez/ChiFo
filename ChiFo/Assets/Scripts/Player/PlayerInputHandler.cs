using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerInputHandler: MonoBehaviour
{
    private InputSystem_Actions _inputActions;
    public Vector2 MoveDirection {get; private set;}
    public Vector2 MousePosition {get; private set;}
    public bool IsAttack {get; private set;}

    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
    }
    private void OnEnable()
    {
        _inputActions.Enable();
        _inputActions.Player.Attack.started += OnAttackStarted;
        _inputActions.Player.Attack.canceled += OnAttackCanceld;
    }
    private void Update()
    {
        MoveDirection = ReadDirectionInput();
        MousePosition = ReadMousePosition();
    }
    private void OnDisable()
    {
        _inputActions.Disable();
    }
    private Vector2 ReadDirectionInput()
    {
        return _inputActions.Player.Move.ReadValue<Vector2>();
    }
    private Vector2 ReadMousePosition()
    {
        return Mouse.current.position.ReadValue();
    }
    private void OnAttackStarted(InputAction.CallbackContext context)
    {
        IsAttack = true;
    }
    private void OnAttackCanceld(InputAction.CallbackContext context)
    {
        IsAttack = false;
    }
}
