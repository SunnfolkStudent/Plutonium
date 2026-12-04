using System;
using Inventory;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerPickupManager : MonoBehaviour
{
    public static SerializedDictionary<GameObject, int> pickupDictionary 
        = new SerializedDictionary<GameObject, int>();

    [SerializeField] public SerializedDictionary<GameObject, int> visibleInventory;

    private bool isPickedUp = false;
    
    private void Update()
    {
        if (Time.frameCount % 30 == 0)
        {
            visibleInventory = pickupDictionary;
        }

        // if (Gamepad.current.buttonWest.wasPressedThisFrame)
        // {
        //     ThrowPickup();
        // }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if(Gamepad.current.buttonEast.wasPressedThisFrame && !isPickedUp)
        {
            Debug.Log("buttonPress");
            if (other.TryGetComponent(out IPickupable pickupable))
            {
                pickupable.OnPickup();
                other.gameObject.SetActive(false);
                Debug.Log("Picked up: " + pickupable);
                isPickedUp = true;
            }
        }
    }
    // private void ThrowPickup()
    // {
    //     Debug.Log("ThrowPickup");
    //     if (visibleInventory != null)
    //     {
    //         Debug.Log("item in Inventory");
    //         if (visibleInventory.ContainsKey(TryGetComponent([gameObject], out IShootable shootable)))
    //         {
    //             Debug.Log("Yeet");
    //             //shootable.OnShoot();
    //         }
    //     }
    // }
}
