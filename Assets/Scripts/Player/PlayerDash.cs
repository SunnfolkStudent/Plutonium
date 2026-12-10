using System;
using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using FMODUnity;

public class PlayerDash : MonoBehaviour
{
    public float dashSpeed = 15f;
    private Rigidbody2D _rigidbody;
    private InputManager _inputManager;
    private CircleCollider2D _collider2D;
    public float dashDuration = 0.3f;
    private float _dashDelay = 1f;
    private bool canDash = true;
    public bool canMove = true;
    public bool Dashing;

    private StudioEventEmitter emitter;

    private PlayerEventReferences fmod;
    private PlayerDamage _playerDamage;


    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _inputManager = GetComponent<InputManager>();
        _collider2D = GetComponent<CircleCollider2D>();

        emitter = GetComponent<StudioEventEmitter>();

        fmod = GetComponent<PlayerEventReferences>();
    }

    public void Dash(Vector2 dashDirection, bool isDashing, EventReference reference)
    {
        if (isDashing && canDash)
        {
            canMove = false;
            Dashing = true;
            _collider2D.radius = 0.1f;
            _rigidbody.linearVelocity = Vector2.zero;
            StartCoroutine(DashCoroutine(dashDirection));
            canDash = false;
            // sfx dash
            RuntimeManager.PlayOneShot(reference, transform.position);
        }
    }

    private IEnumerator DashCoroutine(Vector2 dashDirection)
    { 
        _rigidbody.AddForce(dashDirection * dashSpeed, ForceMode2D.Impulse);
        yield return new WaitForSeconds(dashDuration);
        
        _rigidbody.linearVelocity = Vector2.zero;
        canMove = true;
        Dashing = false;
        _collider2D.radius = 0.5291827f;
        yield return new WaitForSeconds(_dashDelay);
        canDash = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            PlayerDash otherPlayerDash = other.GetComponent<PlayerDash>();
            Rigidbody2D otherRigidbody = other.GetComponent<Rigidbody2D>();
            InputManager otherInput = other.GetComponent<InputManager>();
            if (otherPlayerDash.Dashing == true && Dashing)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                _rigidbody.AddForce(-_inputManager.LookDirection * 12f, ForceMode2D.Impulse);
                otherRigidbody.linearVelocity = Vector2.zero;
                otherRigidbody.AddForce(-otherInput.LookDirection * 12f, ForceMode2D.Impulse);
                // sfx dash parry
                RuntimeManager.PlayOneShot(fmod.DashParry, transform.position);
            }
            
            
            else if (other.gameObject.CompareTag("Player") && Dashing)
            {
                other.GetComponent<CircleCollider2D>().enabled = false;
                _playerDamage = other.GetComponent<PlayerDamage>();
                _playerDamage.isDead = true;
                Destroy(other.gameObject, 0.1f);
                Debug.Log(other.name);
                // sfx dash kill
            }
        }
    }
}
