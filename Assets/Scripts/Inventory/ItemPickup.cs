using UnityEngine;

namespace Inventory
{
public class ItemPickup : MonoBehaviour, IPickupable
{
    public DictionaryAsset aD; //assetDictionary
    public PickupType type;

    private void Start()
    {
        aD.AddToDic();
    }
    public void OnPickup()
    {
        if (!PlayerPickupManager.pickupDictionary.TryAdd(aD.prefabDictionary[type], 1))
        {
            PlayerPickupManager.pickupDictionary[aD.prefabDictionary[type]] += 1;
        }
    }

    // public void OnShoot()
    // {
    //     Debug.Log("HELLOOOO");
    //     Instantiate(aD.prefabDictionary[type], transform.position, transform.rotation);
    //     if(!PlayerPickupManager.pickupDictionary.Remove(aD.prefabDictionary[type]))
    //     {
    //         Debug.Log("ANYTHINGG????");
    //         PlayerPickupManager.pickupDictionary[aD.prefabDictionary[type]] -= 1;
    //     }
    // }
}
}
