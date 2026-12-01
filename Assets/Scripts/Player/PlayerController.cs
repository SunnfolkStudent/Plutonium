using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private PlayerDash _dash;
    private InputManager _input;

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        _dash = GetComponent<PlayerDash>();
        _input = GetComponent<InputManager>();
    }

    private void FixedUpdate()
    {
        _movement.UpdateMovement(_input.MoveDirection);
        _dash.Dash(_input.MoveDirection, _input.DashPressed);
    }
}
