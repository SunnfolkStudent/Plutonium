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
            // gameObject.SetActive(false);
            // Destroy(gameObject, 0.5f);
            
        }
    }
    
    public IEnumerator StunPlayer(bool slowed)
    {
        if (slowed)
        {
            yield return new WaitForSeconds(_stunDelay);
            slowed = false;
            _dash.canMove = true;
            _pickup.canDash = true;
        }

    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger");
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
                     Debug.Log("explosion");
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
}
