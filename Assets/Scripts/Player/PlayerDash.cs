using System;
using UnityEngine;

public class PlayerDash : MonoBehaviour
{ 
    [SerializeField] private float dashSpeed = 5f;
    private Rigidbody2D _rigidbody;

    private void Start() => _rigidbody = GetComponent<Rigidbody2D>();

    public void Dash(Vector2 dashDirection, bool isDashing)
    {
        if (isDashing)
        {
            _rigidbody.linearVelocity = dashSpeed * dashDirection; //will it work???? 

        }
    }
}
