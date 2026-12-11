using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class WinSystem : MonoBehaviour
{
    public static WinSystem Instance;
    GameObject[] activePlayers;
    private TransitionManager _transitionManager;
    private bool _won;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }

        Instance = this;
        DontDestroyOnLoad(this);
        
    }
    private void Start()
    {
        _won = false;
        _transitionManager = GetComponentInChildren<TransitionManager>();
    }

    private void Update()
    {
        activePlayers = GameObject.FindGameObjectsWithTag("Player");
        
        
        if (activePlayers.Length == 1)
        {
            _won = true;
            Debug.Log("You win");
            TransitionManager.Instance.FadeIn();
            
           
            
            // wait for animation to playe (1.8f)
            // load next level
            // reset player/positions?
        }
    }
}
