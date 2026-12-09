using System;
using UnityEngine;
using System.Collections;

public class PlayerDamage : MonoBehaviour
{
    private float _stunDelay = 1.5f;
    private PlayerDash _dash;
    private PlayerMovement _movement;

    private void Start()
    {
       _dash = GetComponent<PlayerDash>();
       _movement = GetComponent<PlayerMovement>();
    }
    public IEnumerator StunPlayer(bool slowed)
    {
        if (slowed)
        {
            yield return new WaitForSeconds(_stunDelay);
            slowed = false;
        }

    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("DamageHazard") && !_movement.isThrown || other.gameObject.CompareTag("Firebar") && !_movement.isThrown)
        {
            Destroy(gameObject);
            if(other.TryGetComponent<IPickupable>(out IPickupable pickupable))
            {
                Destroy(other.gameObject, 0.5f);
            }
            
        }

        if (other.gameObject.CompareTag("Pit"))
        {
            if (!_dash.Dashing && 
                !_movement.isThrown) 
            {
                Destroy(gameObject);
            }
        }
    }
}
