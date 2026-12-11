using UnityEngine;
using System;
using System.Linq;
using FMODUnity;

public class EventReferenceDatabase : MonoBehaviour
{
    public static EventReferenceDatabase Instance { get; private set; }


    [Serializable]
    public class Menu
    {
        public EventReference Focus;
        public EventReference Confirm;

    }

    [Serializable]
    public class Player
    {
        public EventReference Dash;
        public EventReference DashParry;
        public EventReference Pickup;
        public EventReference PitFall;
        public EventReference Throw;
        public EventReference Kill;
        public EventReference LastKill;

    }
    
    [Serializable]
    public class Hazard
    {
        public EventReference BubbleEnter;

    }
    
    [Serializable]
    public class Jingle
    {
        public EventReference AxolotlWin;

    }

    
    public Menu menu;
    public Player player;
    public Hazard hazard;
    public Jingle jingle;
    

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
}

// public class EventReferenceDatabase : MonoBehaviour
// {
//     public class Player
//     {
//         static public EventReference Dash;
//         static public EventReference DashParry;
//         static public EventReference Throw;
//         static public EventReference Kill;
        
//     }
// }