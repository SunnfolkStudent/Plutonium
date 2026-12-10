using System;
using UnityEngine;

namespace Inventory
{
public class ItemPickup : MonoBehaviour, IPickupable, IShootable
{
    private float _maxDistance = 10f;
    private Vector2 _startPosition;
    public bool _isThrown;
    private bool _stopped;
    public bool _isPickedUp;
    private float _distance;

    // private float wallRange = 1f;
    // public GameObject wall;
    
    // [SerializeField] private float _timeAfterThrownTimer;
    // private float _timeAfterThrown = 0.008f;
    //private bool _justSpawned;
    
    private Rigidbody2D _rb;
    private Collider2D _collider;
    

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        //_collider.enabled = false;
    }

    // private void Update()
    // {
    //     _distance = Vector3.Distance(_rb.transform.position, wall.transform.position);
    //     if (_distance < wallRange)
    //     {
    //         print ("turn around");
    //     }
    // }
    
    
    //pickup
    public void OnPickup()
    {
        if(!_isPickedUp)
        {
            _isThrown = false;
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0;
            _rb.bodyType = RigidbodyType2D.Kinematic;

            _collider.enabled = false;
            _isPickedUp = true;
        }
    }

    //shoot
    public void OnShoot(Vector2 ThrowVelocity)
    {
        if(_isPickedUp)
        {
            if (_rb.gameObject.CompareTag("Hazard/SlowHazard"))
            {
                _isThrown = true;
                _rb.bodyType = RigidbodyType2D.Static;
                _collider.isTrigger = true;
                _collider.enabled = true;
                _isPickedUp = false;
            }
            else
            {
                _startPosition = transform.position;
                _isThrown = true;

                _rb.bodyType = RigidbodyType2D.Dynamic;
                _rb.linearVelocity = ThrowVelocity;
                _collider.enabled = true;
                _isPickedUp = false;
            }
        }
        
    }

    private void FixedUpdate()
    {
        if (!_isThrown) return;
        float distanceTraveled =  Vector2.Distance(_startPosition, transform.position);
        if (distanceTraveled >= _maxDistance)
        {
            StopHazard();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // if hit something, stop
        if (_isThrown)
        {
            StopHazard();
        }
    }

    //stop movement
    private void StopHazard()
    {
        _isThrown = false;
        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0;
        Destroy(gameObject, 0.5f);
    }
}
}
