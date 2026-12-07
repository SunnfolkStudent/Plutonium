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
    private PlayerPickupManager _pickup;
    private bool _slowed;
    private PlayerEventReferences fmod;

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        _dash = GetComponent<PlayerDash>();
        _input = GetComponent<InputManager>();
        _damage = GetComponent<PlayerDamage>();
        _pickup = GetComponent<PlayerPickupManager>();
        fmod = GetComponent<PlayerEventReferences>();
        // Initialize (load) all FMOD banks, should be put at initial game startup(?) instead of on player load like here
        FMODUnity.RuntimeManager.LoadBank("Master", true);
    }

    // playerType corresponds to which character is being used (frog, salamander, toad, or axolotl)
    public int playerType = 0;

    private void Update()
    {

        if(_pickup.canDash)
        {

            _dash.Dash(_input.LookDirection, _input.DashPressed, fmod.Dashes[playerType]); //adding ||_pickup.isDashing breaks it
        }
    }

    private void FixedUpdate()
    {
        if(_dash.canMove)
        {
            _movement.UpdateMovement(_input.MoveDirection);
            _pickup.isDashing = false;
        }
    }

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("SlowHazard") && !_slowed)
        {
            _movement._moveSpeed *= 0.5f;
            _dash.dashSpeed *= 0.5f;
            _dash.dashDuration *= 0.5f;
            _slowed = true;
            
        }

        if (other.gameObject.CompareTag("StunHazard") && !_slowed)
        {
            _dash.canMove = false;
            _pickup.canDash = false;
            _slowed = true;
            StartCoroutine(_damage.StunPlayer(_slowed));
            Debug.Log(_slowed);
            Destroy(other.gameObject);
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("SlowHazard") && _slowed)
        {
            _movement._moveSpeed /= 0.5f;
            _dash.dashSpeed /= 0.5f;
            _dash.dashDuration /= 0.5f;
            _slowed = false;
        }
    }

}
