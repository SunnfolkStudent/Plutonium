using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Inventory
{
    [CreateAssetMenu(menuName = "Inventory/Dictionary")]
    public class DictionaryAsset : ScriptableObject
    {
        [SerializeField] public Dictionary<PickupType, GameObject> prefabDictionary = new SerializedDictionary<PickupType, GameObject>();
        public PickupType[] pickupTypes;
        public GameObject[] items;
        
        public void AddToDic()
        {
            for (int i = 0; i < pickupTypes.Length; i++)
            {
                prefabDictionary.Add(pickupTypes[i], items[i]);
            }
        }
    }
    
    

    public enum PickupType
    {
        BomberFly,
        FireFly,
        Barrel
    }
}