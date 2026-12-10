using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Vector2 MoveDirection;// { get; private set; }
    public Vector2 LookDirection;// { get; private set; }
    public bool InteractPressed;//{ get; private set; }
    public bool DashPressed;// { get; private set; }
    public bool MenuLeft;
    public bool MenuRight;
    public bool deactivatePressed;
    
  
    private void Start() => LookDirection = Vector2.right;
    
    private PlayerInput playerInput;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        InteractPressed = playerInput.actions["Interact"].WasPressedThisFrame();
        MoveDirection = playerInput.actions["Move"].ReadValue<Vector2>();
        MenuLeft = playerInput.actions["Left"].WasPressedThisFrame();
        MenuRight = playerInput.actions["Right"].WasPressedThisFrame();
        DashPressed = playerInput.actions["Dash"].WasPressedThisFrame();
        deactivatePressed = playerInput.actions["Deactivate"].WasPressedThisFrame();
        if (MoveDirection != Vector2.zero)
        {
            LookDirection = MoveDirection;
        }
    }

    // private void Update()
    // {
    //     if (MoveDirection != Vector2.zero)
    //     {
    //         LookDirection = MoveDirection;
    //     }
    // }
    //
    //
    // public void OnMove(InputAction.CallbackContext context)
    // {
    //     MoveDirection = context.ReadValue<Vector2>();
    // }
    //
    // public void OnInteract(InputAction.CallbackContext context)
    // {
    //     InteractPressed = context.ReadValueAsButton();
    // }
    //
    // public void OnDash(InputAction.CallbackContext context)
    // { 
    //     DashPressed = context.action.triggered;
    // }
}
