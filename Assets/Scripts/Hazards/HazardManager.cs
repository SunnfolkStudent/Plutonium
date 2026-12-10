using UnityEngine;
using System.Collections.Generic;

public class HazardManager : MonoBehaviour
{
    public static HazardManager Instance {get; private set;}
    public List<GameObject> hazards= new List<GameObject>();
    public List<GameObject> sceneHazards = new List<GameObject>();
    public List<GameObject> spawnPointsHazards = new List<GameObject>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
    }

    // void Start()
    // {
    //     // sceneHazards.Add(GameObject.FindGameObjectWithTag("Hazard"));
    //     
    //     GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
    //     foreach (GameObject obj in allObjects)
    //     {
    //         if (obj.tag.Contains("Hazard/"))
    //         {
    //             sceneHazards.Add(obj);
    //         }
    //     }
    // }
}
