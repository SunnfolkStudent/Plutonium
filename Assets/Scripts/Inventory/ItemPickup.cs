using System;
using Unity.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Inventory
{
    public class ItemPickup : MonoBehaviour, IPickupable, IShootable
    {
        private float _maxDistance = 10f;
        private Vector2 _startPosition;
        public bool _isThrown;
        public bool _stopped;
        public bool _isPickedUp;
        private float _distance;

        private Rigidbody2D _rb;
        private Collider2D _collider;

        public PlayerDamage playerDamage;



        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _stopped = false;
            playerDamage = null;
        }

        // public void Update()
        // {
        //     if (playerDamage.isDead)
        //     {
        //         Destroy(gameObject);
        //     }
        // }


        //pickup
        public void OnPickup()
        {
            if (!_isPickedUp)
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
            if (_isPickedUp)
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
            float distanceTraveled = Vector2.Distance(_startPosition, transform.position);
            if (distanceTraveled >= _maxDistance)
            {
                StopHazard();
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            //can work here, but dont know how to give correct playerDamage to item
            if (gameObject.CompareTag("Hazard/DamageHazard"))
            {
                if (_isThrown && collision.gameObject.CompareTag("Player"))
                {
                    Debug.Log("killed player and died");
                    _rb.linearVelocity = Vector2.zero;
                    playerDamage = collision.gameObject.GetComponent<PlayerDamage>();
                    playerDamage.isDead = true;
                    //Destroy(collision.gameObject, 0.1f);
                    Destroy(gameObject, 0.5f);
                }
                else if (_isThrown)
                {
                    StopHazard();
                }
            }
            // if (_isThrown && !gameObject.CompareTag("Hazard/DamageHazard"))
            // {
            //     StopHazard();
            // }
            else if (_isThrown)
            {
                StopHazard();
            }
        }

        //stop movement
        private void StopHazard()
        {
            Debug.Log("Dead");
            _isThrown = false;
            _rb.linearVelocity = Vector2.zero;
            _rb.angularVelocity = 0;
            _stopped = true;
            if(!gameObject.CompareTag("Hazard/DamageHazard"))
            {
                Destroy(gameObject, 0.5f);
            }
        }
    }
}
