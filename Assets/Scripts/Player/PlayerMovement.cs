using System.Net;
using UnityEngine;

public class PlayerMovement : MonoBehaviour,IPickupable, IShootable
{
    public float _moveSpeed;
    private float _maxDistance = 10f;
    private Vector2 _startPosition;
    public bool isThrown;
    private bool _stopped;
    
    private Collider2D[] _collider;
    private Transform _transform;
    private Rigidbody2D _rigidbody;

    private float _timeAfterThrown = 2f;
    [SerializeField] float _timeAfterThrownTimer;

    private PlayerDash _dash;

    private void Start()
    {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponents<Collider2D>();
        _dash = GetComponent<PlayerDash>();
        _timeAfterThrownTimer = Time.time + _timeAfterThrown;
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
        if (isThrown || _stopped)
        {
            _timeAfterThrownTimer -= Time.deltaTime;
        }
        
        if(_timeAfterThrownTimer <= 0f)
        {
            for(int i = 0; i < _collider.Length; i++)
            {
                _collider[i].enabled = true;
            }
        }
    }

    public void OnPickup()
    {
        isThrown = false;
        _stopped = false;
        for(int i = 0; i < _collider.Length; i++)
        {
            _collider[i].enabled = false;
            Debug.Log("Safe");
        }
        _rigidbody.linearVelocity = Vector2.zero;
        _timeAfterThrownTimer = Time.deltaTime + _timeAfterThrown;
    }
    public void OnShoot(Vector2 throwForce)
    {
        _startPosition = transform.position;
        isThrown = true;
        
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.linearVelocity = throwForce;
        _dash.Dashing = true;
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
        Debug.Log("Stop");
        _rigidbody.linearVelocity = Vector2.zero;
        _dash.Dashing = false;
        isThrown = false;
        _stopped = true;
    }
}
