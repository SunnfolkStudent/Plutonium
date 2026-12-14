using System;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;

public class WinSystem : MonoBehaviour
{
    //public static WinSystem Instance;
    GameObject[] activePlayers;
    private TransitionManager _transitionManager;
    private bool _won;

    private int _score;
    [SerializeField] private TMP_Text _scoreText;
    

    private void Awake()
    {
        // if (Instance != null && Instance != this)
        // {
        //     Destroy(gameObject);
        // }
        //
        // Instance = this;
        // DontDestroyOnLoad(this);
        _won = false;
        
    }
    private void Start()
    {
        _won = false;
        _transitionManager = GetComponentInChildren<TransitionManager>();
    }

    private void Update()
    {
        activePlayers = GameObject.FindGameObjectsWithTag("Player");
        
        Debug.Log(_won);
        
        if (activePlayers.Length <= 1)
        {
            _won = true;
            Debug.Log("You win");
            //_score++;
           // _scoreText.text = "Score: " + _score;
            
            
           
            
            // wait for animation to playe (1.8f)
            // load next level
            // reset player/positions?
        }
        if(_won && Gamepad.current.buttonNorth.isPressed)
        {
            _won = false;
            TransitionManager.Instance.FadeIn();
        }
    }
}
