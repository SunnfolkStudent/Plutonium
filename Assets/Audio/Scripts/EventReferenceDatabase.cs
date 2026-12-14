using UnityEngine;
using System;
using System.Linq;
using FMODUnity;

// Unity sucks
// Don't use this class
public class EventReferenceDatabase : MonoBehaviour
{
    // public static EventReferenceDatabase Instance { get; private set; }

    // [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    // private static void Initialize()
    // {
    //     if (Instance == null)
    //     {
    //         GameObject managerObject = new GameObject(nameof(EventReferenceDatabase));
    //         Instance = managerObject.AddComponent<EventReferenceDatabase>();
    //         DontDestroyOnLoad(managerObject);
    //     }
    // }


    // [Serializable]
    // public class Menu
    // {
    //     public EventReference Focus;
    //     public EventReference Confirm;

    // }

    // [Serializable]
    // public class Player
    // {
    //     public EventReference Dash;
    //     public EventReference DashParry;
    //     public EventReference Pickup;
    //     public EventReference PitFall;
    //     public EventReference Throw;
    //     public EventReference Kill;
    //     public EventReference LastKill;

    // }
    
    // [Serializable]
    // public class Hazard
    // {
    //     public EventReference BubbleEnter;

    // }
    
    // [Serializable]
    // public class Jingle
    // {
    //     public EventReference AxolotlWin;

    // }

    
    // public Menu menu;
    // public Player player;
    // public Hazard hazard;
    // public Jingle jingle;
    

    // private void Awake()
    // {
    //     if (Instance != null && Instance != this)
    //     {
    //         Destroy(gameObject);
    //         return;
    //     }
    //     Instance = this;
    //     DontDestroyOnLoad(gameObject);
    // }
}