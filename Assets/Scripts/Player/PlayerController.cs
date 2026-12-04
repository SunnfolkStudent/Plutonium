using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private PlayerDash _dash;
    private InputManager _input;
    private PlayerDamage _damage;

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        _dash = GetComponent<PlayerDash>();
        _input = GetComponent<InputManager>();
        _damage = GetComponent<PlayerDamage>();
    }

    private void Update()
    {
        _dash.Dash(_input.LookDirection, _input.DashPressed);
    }

    private void FixedUpdate()
    {
        if(_dash.canMove)
        {
            _movement.UpdateMovement(_input.MoveDirection);
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("SlowHazard"))
        {
            _movement._moveSpeed *= 0.5f;
            
        }
    }

}
