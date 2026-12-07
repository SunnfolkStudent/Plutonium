using System;
using UnityEngine;
using System.Collections;

public class PlayerDamage : MonoBehaviour
{
    private float _stunDelay = 1.5f;
    private PlayerDash _dash;

    private void Start()
    {
       _dash = GetComponent<PlayerDash>();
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
        if (other.gameObject.CompareTag("DamageHazard"))
        {
            Destroy(gameObject);
            if(other.TryGetComponent<IPickupable>(out IPickupable pickupable))
            {
                Destroy(other.gameObject, 0.5f);
            }
            
        }

        if (other.gameObject.CompareTag("Pit"))
        {
            if (!_dash.Dashing) 
            {
                Destroy(gameObject);
            }
        }
    }
}
