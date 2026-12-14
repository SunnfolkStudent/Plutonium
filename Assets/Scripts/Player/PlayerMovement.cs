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
    [SerializeField] private Rigidbody2D _rigidbody;

    private float _timeAfterThrown = 2f;
    [SerializeField] float _timeAfterThrownTimer;

    private int _playerLayer;
    private int _hazardLayer;

    // private float _xAxis;
    // private float _yAxis;
     private float _rotationSpeed = 720f;

    private Vector2 _direction;

    private PlayerDash _dash;

    private void Start()
    {
        _transform = GetComponent<Transform>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _collider = GetComponents<Collider2D>();
        _dash = GetComponent<PlayerDash>();
        _timeAfterThrownTimer = Time.time + _timeAfterThrown;
        
        _playerLayer = LayerMask.NameToLayer("Player");
        _hazardLayer = LayerMask.NameToLayer("Hazard");
        Physics2D.IgnoreLayerCollision(_hazardLayer, _playerLayer ,false);
    }

    public void UpdateMovement(Vector2 moveDirection)
    {
        if (isThrown) return;
        _rigidbody.linearVelocity = moveDirection * _moveSpeed;


        if (moveDirection.sqrMagnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.y) * Mathf.Rad2Deg;
            
            Quaternion targetRotation = Quaternion.Euler(0, 0, -targetAngle);
            
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
        }
        
        
        
        
        // _xAxis = moveDirection.x;
        // _yAxis = moveDirection.y;
        // float targetAngle = Mathf.Atan2(_yAxis, _xAxis) * Mathf.Rad2Deg;
        // Quaternion targetRotation = Quaternion.Euler(0, 0, -targetAngle);
        // transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, Time.deltaTime * _rotateSpeed);
        //Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(moveDirection), Time.DeltaTime * lookSpeed)

        if (moveDirection != Vector2.zero)
        {
            //_transform.localScale = new Vector2(Mathf.Sign(moveDirection.x), _transform.localScale.y);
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
            Physics2D.IgnoreLayerCollision(_hazardLayer, _playerLayer ,false);
        }
    }

    public void OnPickup()
    {
        isThrown = false;
        _stopped = false;
        // for(int i = 0; i < _collider.Length; i++)
        // {
        //     _collider[i].enabled = false;
        // }
        _rigidbody.linearVelocity = Vector2.zero;
        Physics2D.IgnoreLayerCollision(_hazardLayer, _playerLayer ,true);
        _timeAfterThrownTimer = Time.deltaTime + _timeAfterThrown;
    }
    public void OnShoot(Vector2 throwForce)
    {
        _startPosition = transform.position;
        isThrown = true;
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.linearVelocity = throwForce;
        // for (int i = 0; i < _collider.Length; i++)
        // {
        //     if (_collider[i].isTrigger)
        //     {
        //         _collider[i].enabled = true;
        //     }
        // }
        _dash.Dashing = true;
    }
    private void FixedUpdate()
    {
        if (!isThrown) return;
        float distanceTraveled =  Vector2.Distance(_startPosition, transform.position);
        if (distanceTraveled >= _maxDistance)
        {
            Debug.Log("Stop");
            StopHazard();
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // if hit something, stop
        if (isThrown)
        {
            Debug.Log(collision.gameObject.name);
            Debug.Log("Bonk");
            StopHazard();
        }
    }

    private void StopHazard()
    {
        Debug.Log("Stoppps");
        _rigidbody.linearVelocity = Vector2.zero;
        _dash.Dashing = false;
        isThrown = false;
        _stopped = true;
    }
}
