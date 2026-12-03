using System;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

public class PlayerDash : MonoBehaviour
{
    [SerializeField] private float dashSpeed = 15f;
    private Rigidbody2D _rigidbody;
    [SerializeField] private float dashDuration = 0.3f;
    private float _dashDelay = 1f;
    private bool canDash = true;
    public bool canMove = true;
    private bool _dashes;

    private void Start() => _rigidbody = GetComponent<Rigidbody2D>();

    public void Dash(Vector2 dashDirection, bool isDashing)
    {
        print("lvl1");
        if (isDashing && canDash)
        {
            print("lvl2");
            canMove = false;
            _dashes = true;
            _rigidbody.linearVelocity = Vector2.zero;
           StartCoroutine(DashCoroutine(dashDirection));
           canDash = false;
        }
    }

    private IEnumerator DashCoroutine(Vector2 dashDirection)
    {
        print("lvl2");
        _rigidbody.AddForce(dashDirection * dashSpeed, ForceMode2D.Impulse);
        
        yield return new WaitForSeconds(dashDuration);
        
        _rigidbody.linearVelocity = Vector2.zero;
        canMove = true;
        _dashes = false;
        yield return new WaitForSeconds(_dashDelay);
        canDash = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player") && _dashes)
        {
            other.GetComponent<CircleCollider2D>().enabled = false;
            Destroy(other.gameObject);
            Debug.Log(other.name);
        }
    }
}
