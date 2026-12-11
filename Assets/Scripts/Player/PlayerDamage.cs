using System;
using UnityEngine;
using System.Collections;
using Inventory;
using UnityEngine.InputSystem;

public class PlayerDamage : MonoBehaviour
{
    private float _stunDelay = 1.5f;
    private PlayerDash _dash;
    private PlayerMovement _movement;
    public bool isDead;
    
    private PlayerPickupManager _pickup;
    private ItemPickup _itemPickup;
    
    private Gamepad _gamepad;

    private void Start()
    {
       _dash = GetComponent<PlayerDash>();
       _movement = GetComponent<PlayerMovement>();
       _pickup = GetComponent<PlayerPickupManager>();
       isDead = false;
    }

    private void Update()
    {
        if (isDead)
        {
            HapticsManager.Instance.StartHaptics();
            gameObject.SetActive(false);
            Destroy(gameObject, 0.5f);
            Debug.Log("Dead");
        }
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
            // Debug.Log("explosion death");
            // isDead = true;
            // Destroy(gameObject, 0.1f);
            // if(other.TryGetComponent<IPickupable>(out IPickupable pickupable))
            // {
            //     Destroy(other.gameObject, 0.5f);
            // }
            
             if(!other.TryGetComponent(out IPickupable pickup))
             {
                 isDead = true;
                 //Destroy(gameObject, 0.1f);
                 if(other.TryGetComponent<IPickupable>(out IPickupable pickupable))
                 {
                     Destroy(other.gameObject, 0.5f);
                 }
            }
             else
             {
                 Debug.Log("WOAw");
                 _itemPickup = other.gameObject.GetComponent<ItemPickup>();
                 Debug.Log("WOaw2");
                 if (_itemPickup == null) return;
                 Debug.Log("Woaw3");
                 if (_itemPickup._stopped)
                 {
                     Debug.Log("explosiondeath");
                     isDead = true;
                     //Destroy(gameObject, 0.1f);
                 }
             }
            
            
        }

        if (other.gameObject.CompareTag("Hazard/Pit"))
        {
            if (!_dash.Dashing && 
                !_movement.isThrown) 
            {
                isDead = true;
                //Destroy(gameObject, 0.1f);
            }
        }
    }

    // private void OnCollisionEnter2D(Collision2D collision)
    // {
    //     //in here it doesn't kill player nor object (because of _pickup._isThrown is not read as true for other player) 
    //     // in itemPickup the isDead will not work (because multiple players, multiple playerdamage instances)
    //     if (collision.gameObject.CompareTag("Hazard/DamageHazard"))
    //     {
    //         _itemPickup = collision.gameObject.GetComponent<ItemPickup>();
    //         if (_itemPickup == null) return;
    //         if (_itemPickup._isThrown)
    //         {
    //             //_pickup._itemPickup._isThrown, makes this work, though unity complains (nullReference Exception on other player)
    //             // and it's very much NOT clean code :sob:
    //             Debug.Log("killed player and died");
    //             isDead = true;
    //            // Destroy(gameObject, 0.1f);
    //             Destroy(collision.gameObject, 0.5f);
    //         }
    //     }
    // }
}
