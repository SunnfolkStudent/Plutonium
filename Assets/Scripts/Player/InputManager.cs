using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private InputSystem_Actions _inputSystem;
    
    public Vector2 MoveDirection { get; private set; }
    public Vector2 LookDirection { get; private set; }
    public bool InteractPressed { get; private set; }
    public bool DashPressed { get; private set; }
    private Vector2 _moveInput;

    private void Start() => LookDirection = Vector2.right;

    private void Update()
    {
        MoveDirection = SetMoveDirection();
        if(MoveDirection != Vector2.zero) LookDirection = MoveDirection;

        InteractPressed = _inputSystem.Player.Interact.WasPressedThisFrame();
        DashPressed = _inputSystem.Player.Dash.WasPressedThisFrame();
    }
    
    private void Awake() { _inputSystem = new InputSystem_Actions(); }
    
    private void OnEnable() { _inputSystem.Enable(); }
    
    private void OnDisable() { _inputSystem.Disable(); }
    
    public void OnMove(InputValue input)
    {
        Vector2 direction;
        direction = input.Get<Vector2>();
        
        //_movement.UpdateMovement(_input.MoveDirection);
    }
    
    #region 8 DIR MOVEMENT

    private bool[] _DIR8 = { false, false, false, false, false, false, false, false };
    private readonly Vector2[] _moveDirection = { new Vector2(-1, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(0, -1), new Vector2(-.7f, .7f), new Vector2(.7f, .7f), new Vector2(-.7f, -.7f), new Vector2(.7f, -.7f)};

    [SerializeField] private List<Vector2> directions;

    private Vector2 SetMoveDirection()
    {
        _DIR8[0] = _inputSystem.Player.Left.IsPressed();
        _DIR8[1] = _inputSystem.Player.Right.IsPressed();
        _DIR8[2] = _inputSystem.Player.Up.IsPressed();
        _DIR8[3] = _inputSystem.Player.Down.IsPressed();
        
        _DIR8[4] = _inputSystem.Player.Left.IsPressed() && _inputSystem.Player.Up.IsPressed();
        _DIR8[5] = _inputSystem.Player.Right.IsPressed() && _inputSystem.Player.Up.IsPressed();
        _DIR8[6] = _inputSystem.Player.Left.IsPressed() && _inputSystem.Player.Down.IsPressed();
        _DIR8[7] = _inputSystem.Player.Right.IsPressed() && _inputSystem.Player.Down.IsPressed();

        for (int i = 0; i < _DIR8.Length; i++)
        {
            if (_DIR8[i] && !directions.Contains(_moveDirection[i]))
            {
                directions.Add(_moveDirection[i]);
            }
            else if (_DIR8[i] == false)
            {
                directions.Remove(_moveDirection[i]);
            }
        }

        if (_inputSystem.Player.Move.IsPressed())
        {
            
            _moveInput = Gamepad.current.leftStick.ReadValue();
            return _moveInput;
        }
        else
        {
            return directions.Count > 0 ? directions.Last() : Vector2.zero;
        }
    }

    #endregion
}
