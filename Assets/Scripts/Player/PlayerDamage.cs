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
            for (int i = 0; i < HazardManager.Instance.sceneHazards.Count; i++)
            {
                if (HazardManager.Instance.sceneHazards[i].TryGetComponent(out ItemPickup itemPickup))
                {
                    if(itemPickup._isPickedUp)
                    {
                        Destroy(HazardManager.Instance.sceneHazards[i].gameObject);
                    }
                }
            }
            gameObject.SetActive(false);
            Destroy(gameObject, 0.5f);
            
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
             if(!other.TryGetComponent(out IPickupable pickup))
             {
                 isDead = true;
                 if(other.TryGetComponent<IPickupable>(out IPickupable pickupable))
                 {
                     Destroy(other.gameObject, 0.5f);
                 }
             }
             else
             {
                 _itemPickup = other.gameObject.GetComponent<ItemPickup>();
                 if (_itemPickup == null) return;
                 if (_itemPickup._stopped)
                 {
                     isDead = true;
                 }
             }
            
            
        }

        if (other.gameObject.CompareTag("Hazard/Pit"))
        {
            if (!_dash.Dashing && 
                !_movement.isThrown) 
            {
                isDead = true;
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
