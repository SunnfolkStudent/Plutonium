using System;
using Inventory;
using UnityEngine;
using UnityEngine.InputSystem;
using FMODUnity;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private PlayerMovement _movement;
    private PlayerDash _dash;
    private InputManager _input;
    private PlayerDamage _damage;
    private PlayerPickupManager _pickup;
    private ItemPickup _pickupItem;

    private bool _slowed;
    

    private void Start()
    {
        _movement = GetComponent<PlayerMovement>();
        _dash = GetComponent<PlayerDash>();
        _input = GetComponent<InputManager>();
        _damage = GetComponent<PlayerDamage>();
        _pickup = GetComponent<PlayerPickupManager>();

        
        Scene currentScene = SceneManager.GetActiveScene();
        if (currentScene.name == SceneManager.GetSceneByBuildIndex(0).name) //bro
        {
            _dash.enabled = false;
            _pickup.enabled = false;
            _movement.enabled = false;
            _damage.enabled = false;
            _dash.gameObject.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);
            _dash.gameObject.GetComponent<PlayerController>().enabled = false;
        }
    }

    // playerType corresponds to which character is being used (frog, salamander, toad, or axolotl)
    public int playerType = 0;

    private void Update()
    {

        if(_pickup.canDash)
        {
            _dash.Dash(_input.LookDirection, _input.DashPressed); //adding ||_pickup.isDashing breaks it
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
        if (other.gameObject.CompareTag("Hazard/SlowHazard") && !_slowed)
        {
            _movement._moveSpeed *= 0.5f;
            _dash.dashSpeed *= 0.5f;
            _dash.dashDuration *= 0.5f;
            _slowed = true;

        }

        if (other.gameObject.CompareTag("Hazard/StunHazard") && !_slowed)
        {
            _pickupItem =  other.gameObject.GetComponent<ItemPickup>();
            if (_pickupItem._isThrown)
            {
                _dash.canMove = false;
                _pickup.canDash = false;
                _slowed = true;
                StartCoroutine(_damage.StunPlayer(_slowed));
                Debug.Log(_slowed);
                Destroy(other.gameObject); 
            }
        }
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Hazard/SlowHazard") && _slowed)
        {
            _movement._moveSpeed /= 0.5f;
            _dash.dashSpeed /= 0.5f;
            _dash.dashDuration /= 0.5f;
            _slowed = false;
        }
    }

}
