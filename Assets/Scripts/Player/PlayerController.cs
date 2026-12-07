using System;
using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;

public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private PlayerDash _dash;
    private InputManager _input;
    private PlayerDamage _damage;
    private PlayerEventReferences fmod;

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        _dash = GetComponent<PlayerDash>();
        _input = GetComponent<InputManager>();
        _damage = GetComponent<PlayerDamage>();
        fmod = GetComponent<PlayerEventReferences>();
        // Initialize (load) all FMOD banks, should be put at initial game startup(?)
        FMODUnity.RuntimeManager.LoadBank("Master", true);
    }

    // playerType corresponds to which character is being used (frog, salamander, toad, or axolotl)
    public int playerType = 0;

    private void Update()
    {
        _dash.Dash(_input.LookDirection, _input.DashPressed, fmod.Dashes[playerType]);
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
