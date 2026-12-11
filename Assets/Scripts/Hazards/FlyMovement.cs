using System;
using Inventory;
using UnityEngine;
using Random = UnityEngine.Random;

public class FlyMovement : MonoBehaviour
{
   private Rigidbody2D _rigidBody;
   [SerializeField] private float speed;
   private Vector2 _movement;
   private float _timeLeftTimer;
   [SerializeField] float _timeLeft = 2f;
   private ItemPickup _itemPickup;
   
   private Animator _animator;

   private void Start()
   {
      _rigidBody = GetComponent<Rigidbody2D>();
      _itemPickup = GetComponent<ItemPickup>();
      _animator = GetComponent<Animator>();
      _itemPickup = GetComponent<ItemPickup>();
   }

   private void Update()
   {
        _timeLeftTimer -= Time.deltaTime;
        if (_timeLeftTimer <= 0)
        {
            _movement = new Vector2(Random.Range(-1f, 1f), Random.Range(-1f, 1f));
            _timeLeftTimer = Time.deltaTime + _timeLeft;
        }
   }

   private void FixedUpdate()
   {
       if (!_itemPickup._isPickedUp && !_itemPickup._isThrown && !_itemPickup._stopped)
       {
           _rigidBody.linearVelocity = _movement * speed;
       }
   }
   

   private void OnCollisionEnter2D(Collision2D collision)
   {
       if (collision.gameObject.layer != LayerMask.NameToLayer("Hazard"))
       {
           if(_itemPickup._stopped || _itemPickup._isThrown)
           {
               Debug.Log("Boom");
               _animator.SetTrigger("boom");
           }
       }
   }

   public void BeBigger()
   {
       transform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
   }

   private void Death()
   {
       Destroy(gameObject);
   }
}
