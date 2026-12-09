using System;
using Inventory;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerPickupManager : MonoBehaviour
{
    private float _range = 1.5f;
    private float _distance; //distance between player and object
    private float _throwForce = 65f;
    private Vector2 _direction;
    private float _distancefromPlayer = 1.5f; //cant be too short or it collides with player on shoot
    private float _distanceFromBarrel = 0.5f;
    private float _rotation;
    public bool canDash;
    public bool isDashing;
    
    private GameObject _heldHazard;
   [SerializeField] private Rigidbody2D _rb;
   private Collider2D _playerCollider;
   private Collider2D _hazardCollider;
   
   private InputManager _inputManager;

    private void Start()
    {
        canDash = true;
        _rb = GetComponent<Rigidbody2D>();
        _playerCollider = _rb.GetComponent<Collider2D>();
        _inputManager = GetComponent<InputManager>();
    }

    private void Update()
    {
        _direction = _inputManager.LookDirection;
        if (_heldHazard != null)
        {
            if (_heldHazard.CompareTag("Barell"))
            {
                _rotation = Mathf.Atan2(_rb.transform.position.y - _heldHazard.transform.position.y, 
                    _rb.transform.position.x - _heldHazard.transform.position.x) * Mathf.Rad2Deg;
                //somehow player only get shot if behindoffsetplayer is _direction * _distancefromPlayer
                // and _distancefromPlayer > 1
                Vector3 behindOffsettPlayer = _direction * _distanceFromBarrel;
                _rb.transform.position = _heldHazard.transform.position + behindOffsettPlayer;
                _heldHazard.transform.localRotation = Quaternion.Euler(0f, 0f, _rotation - 90f);
                //player in barrel
            }
            else
            {
                Vector3 behindOffsett = _direction * _distancefromPlayer;
                _heldHazard.transform.position = _rb.transform.position + behindOffsett;
            }
        }

        if (Gamepad.current.buttonEast.wasPressedThisFrame)
        {
            if (_heldHazard == null)
            {
                TryPickupHazard();
            }
            else
            {
                ThrowHazard();
            }
        }
    }

    private void TryPickupHazard()
    {
        for (int i = 0; i < HazardManager.Instance.sceneHazards.Count; i++)
        {
            if (HazardManager.Instance.sceneHazards[i].gameObject.CompareTag("Barell"))
            {
                GameObject barell = HazardManager.Instance.sceneHazards[i];

                if (!_rb.gameObject.TryGetComponent(out IPickupable pickupables)) continue;
                
                _distance = Vector3.Distance(_rb.transform.position, barell.transform.position); 
                if (_distance < _range && _rb.TryGetComponent(out IPickupable pickup))
                {
                    _heldHazard = barell;
                    pickup.OnPickup();
                    canDash = false;

                    break;
                }
            }
            else
            {
                GameObject hazard = HazardManager.Instance.sceneHazards[i];

                if (!hazard.TryGetComponent(out IPickupable pickupable)) continue;
            
                _hazardCollider = HazardManager.Instance.sceneHazards[i].GetComponent<Collider2D>();
                _distance = Vector3.Distance(_rb.transform.position, hazard.transform.position); 
                if (_distance < _range && hazard.TryGetComponent(out IPickupable pickups))
                {
                    _heldHazard = hazard;
                    pickups.OnPickup();
                    canDash = false;

                    break;
                }
            }
            
        }
    }

    private void ThrowHazard()
    {
        if (_heldHazard.TryGetComponent(out IShootable shootable))
        {
            shootable.OnShoot(_throwForce * _direction);
            Debug.Log("itemshoot");
            canDash = true;
        }
        if (_heldHazard.gameObject.CompareTag("Barell") && _rb.TryGetComponent(out IShootable shootables))
        {
            shootables.OnShoot(_throwForce * _direction);
            Debug.Log("playershoot");
            canDash = true;
            isDashing = true;
        }

        _heldHazard = null;

    }
}
