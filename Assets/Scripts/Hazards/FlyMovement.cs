using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class FlyMovement : MonoBehaviour
{
   private Rigidbody2D _rigidBody;
   [SerializeField] private float speed;
   private Vector2 _movement;
   private float _timeLeftTimer;
   [SerializeField] float _timeLeft = 2f;
   
   private Vector3 _startPosition;
   private float _posX;
   private float _posY;

   private void Start()
   {
      _rigidBody = GetComponent<Rigidbody2D>();
      _startPosition = transform.position;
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
       _rigidBody.linearVelocity = _movement * speed;
   }
}
