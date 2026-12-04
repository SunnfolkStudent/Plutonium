using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class HazardSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _spawnedObject;
    private GameObject _currentSpawnedObject;
    private GameObject[] hazardSlots;
    [SerializeField] private GameObject _hazardObject;
    private bool _spawned = false;
    
    private void Update()
    {
        if(!_spawned)
        {
            for (int i = 0; i < HazardManager.Instance.hazards.Count; i++)
            {
               _hazardObject = HazardManager.Instance.hazards[i];
                _spawnedObject = Instantiate(_hazardObject, transform.position, Quaternion.identity);
                _currentSpawnedObject = _spawnedObject;
               
                Debug.Log(HazardManager.Instance.hazards[i].name);
            }
            _spawned = true;
        }
    }

    private void DisplayHazards(int i)
    {
        hazardSlots[i].gameObject.SetActive(true);
       // hazardSlots[i].transform.GetChild(0).GetComponent<Image>().sprite = HazardManager.Instance.hazards[i].sprite;
    }
}
