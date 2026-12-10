using System;
using UnityEngine;
using System.Collections;

public class PlayerDamage : MonoBehaviour
{
    private float _stunDelay = 1.5f;
    private PlayerDash _dash;
    private PlayerMovement _movement;
    
    private PlayerPickupManager _pickup;

    private void Start()
    {
       _dash = GetComponent<PlayerDash>();
       _movement = GetComponent<PlayerMovement>();
       _pickup = GetComponent<PlayerPickupManager>();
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
        if (other.gameObject.CompareTag("Hazard/DamageHazard") && !_movement.isThrown || other.gameObject.CompareTag("Hazard/Firebar") && !_movement.isThrown)
        {
            if(!other.TryGetComponent(out IPickupable pickup))
            {
                Destroy(gameObject);
                if(other.TryGetComponent<IPickupable>(out IPickupable pickupable))
                {
                    Destroy(other.gameObject, 0.5f);
                }
            }
            else
            {
                if (_pickup._isThrown)
                {
                    Destroy(gameObject);
                    Destroy(other.gameObject, 0.5f);
                }
            }
            
        }

        if (other.gameObject.CompareTag("Hazard/Pit"))
        {
            if (!_dash.Dashing && 
                !_movement.isThrown) 
            {
                Destroy(gameObject);
            }
        }
    }
}
