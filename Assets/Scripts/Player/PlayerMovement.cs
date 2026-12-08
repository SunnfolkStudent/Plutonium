using System.Net;
using UnityEngine;

public class PlayerMovement : MonoBehaviour,IPickupable, IShootable
{
    public float _moveSpeed;
    private float _maxDistance = 10f;
    private Vector2 _startPosition;
    public bool isThrown;
    
    private Collider2D _collider;
    private Transform _transform;
    private Rigidbody2D _rigidbody;

    private float _timeAfterThrown = 1f;
    private float _timeAfterThrownTimer;

    private PlayerDash _dash;

    private void Start()
    {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _dash = GetComponent<PlayerDash>();
    }

    public void UpdateMovement(Vector2 moveDirection)
    {
        if (isThrown) return;
        _rigidbody.linearVelocity = moveDirection * _moveSpeed;

        if (moveDirection != Vector2.zero)
        {
            _transform.localScale = new Vector2(Mathf.Sign(moveDirection.x), _transform.localScale.y);
        }
    }

    private void Update()
    {
        if (isThrown)
        {
            _timeAfterThrownTimer -= Time.deltaTime;
        }
    }

    public void OnPickup()
    {
        isThrown = false;
        _collider.enabled = false;
        _rigidbody.linearVelocity = Vector2.zero;
    }
    public void OnShoot(Vector2 throwForce)
    {
        _startPosition = transform.position;
        isThrown = true;
        
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.linearVelocity = throwForce;
        _dash.Dashing = true;
        if(_timeAfterThrownTimer <= 0f)
        {
            _collider.enabled = true;
            _timeAfterThrownTimer = Time.time + _timeAfterThrown;
        }
    }
    private void FixedUpdate()
    {
        if (!isThrown) return;
        float distanceTraveled =  Vector2.Distance(_startPosition, transform.position);
        if (distanceTraveled >= _maxDistance)
        {
            StopHazard();
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // if hit something, stop
        if (isThrown)
        {
            StopHazard();
        }
    }

    private void StopHazard()
    {
        isThrown = false;
        _dash.Dashing = false;
        _rigidbody.linearVelocity = Vector2.zero;
    }
}
