using Inventory;
using UnityEngine;

public class PlayerPickupManager : MonoBehaviour
{
    private float _range = 1.5f;
    private float _distance; //distance between player and object
    private float _throwForce = 35f; 
    private Vector2 _direction;
    private float _distancefromPlayer = 1.5f; //cant be too short or it collides with player on shoot
    private float _distanceFromBarrel = 0.5f;
    private float _rotation;
    public bool canDash;
    public bool isDashing;
    
    [SerializeField] private bool _isPickedUp;
    public bool _isThrown;
    
    private GameObject _heldHazard;
   [SerializeField] private Rigidbody2D _rb;
   private Collider2D _playerCollider;
   private Collider2D _hazardCollider;
   
   private InputManager _inputManager;
   [SerializeField] public ItemPickup _itemPickup;
   private PlayerDamage _playerDamage;

    private void Start()
    {
        canDash = true;
        
        _rb = GetComponent<Rigidbody2D>();
        _playerCollider = _rb.GetComponent<Collider2D>();
        _inputManager = GetComponent<InputManager>();
        _playerDamage = GetComponent<PlayerDamage>();
        
        _isThrown = false;
        _heldHazard = null;
        _itemPickup = null;
    }

    private void Update()
    {
        _direction = _inputManager.LookDirection;
        if (_heldHazard != null)
        {
            _itemPickup = _heldHazard.GetComponent<ItemPickup>();
            
            if (_heldHazard.CompareTag("Hazard/Barell"))
            {
                _rotation = Mathf.Atan2(_rb.transform.position.y - _heldHazard.transform.position.y,
                    _rb.transform.position.x - _heldHazard.transform.position.x) * Mathf.Rad2Deg;
                Vector3 behindOffsettPlayer = _direction * _distanceFromBarrel;
                _rb.transform.position = _heldHazard.transform.position + behindOffsettPlayer;
                _heldHazard.transform.localRotation = Quaternion.Euler(0f, 0f, _rotation - 90f);
            }
            else
            {
                Vector3 behindOffsett = _direction * _distancefromPlayer;
                _heldHazard.transform.position = _rb.transform.position + behindOffsett;
            }
            
        }
        if (_inputManager.InteractPressed)
        {
            if (_heldHazard == null && !_isPickedUp)
            {
                TryPickupHazard();
            }
            else if (_heldHazard != null && _isPickedUp)
            {
                ThrowHazard();
            }
        }
    }

    private void TryPickupHazard()
    {
        for (int i = 0; i < HazardManager.Instance.sceneHazards.Count; i++)
        {
            if (HazardManager.Instance.sceneHazards[i].gameObject.CompareTag("Hazard/Barell"))
            {
                GameObject barell = HazardManager.Instance.sceneHazards[i];
                
                _itemPickup = barell.GetComponent<ItemPickup>();
                
                if (!_rb.gameObject.TryGetComponent(out IPickupable pickupables)) continue;
                
                _distance = Vector3.Distance(_rb.transform.position, barell.transform.position); 
                
                if (_distance < _range && _rb.TryGetComponent(out IPickupable pickup))
                { ;
                    if(!_itemPickup._isPickedUp) 
                    {
                        _isPickedUp = true;
                        _isThrown = false;
                        _heldHazard = barell;
                    }
                    
                    pickup.OnPickup();
                    canDash = false;

                    break;
                }
            }
            else
            {
                GameObject hazard = HazardManager.Instance.sceneHazards[i];

                if (!hazard.TryGetComponent(out IPickupable pickupable)) continue;
                
                _itemPickup = hazard.GetComponent<ItemPickup>();
                _hazardCollider = HazardManager.Instance.sceneHazards[i].GetComponent<Collider2D>();
                _distance = Vector3.Distance(_rb.transform.position, hazard.transform.position);
                
                if (_distance < _range && hazard.TryGetComponent(out IPickupable pickups))
                {
                    if(!_itemPickup._isPickedUp)
                    {
                        _isPickedUp = true;
                        _isThrown = false;
                        _heldHazard = hazard;
                    }

                    pickups.OnPickup();
                    canDash = false;

                    break;
                }
            }
            
        }
    }

    private void ThrowHazard()
    {
        if (_heldHazard.gameObject.CompareTag("Hazard/Barell") && _rb.TryGetComponent(out IShootable shootables))
        {
            shootables.OnShoot(_throwForce * _direction);
            canDash = true;
            isDashing = true;
        }
        if (_heldHazard.TryGetComponent(out IShootable shootable))
        {
            shootable.OnShoot(_throwForce * _direction);
            canDash = true;
        }
        

        _itemPickup = null;
        _isPickedUp = false;
        _isThrown = true;

        _heldHazard = null;
    }
}
