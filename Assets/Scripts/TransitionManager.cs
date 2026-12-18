using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{ 
    private Animator animator;
    
    public EventSystem eventSystem; 
    
    [Header("First Selected Buttons")]
    public GameObject StartButton; 
    public GameObject QuitButton; 
    public GameObject ExtrasButton; 
    public GameObject Settings; 
    
    public string currentScene; 
    
    private PlayerPickupManager _pickup;
    
    public static TransitionManager Instance;
    private bool _levelLoaded;

    private void Awake()
    {
        animator = GetComponent<Animator>();

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        
        // if (SceneManager.GetActiveScene().name == "Main Menu BETTER")
        // {
        //     eventSystem.firstSelectedGameObject = QuitButton; 
        // }

        switch (currentScene)
        {
            case "Extras": eventSystem.firstSelectedGameObject = ExtrasButton; 
                break;
            
                
        }
    }

    void Start()
    {
        animator.Play("Fade Out");
        _levelLoaded = false;
        currentScene = SceneManager.GetActiveScene().name;
        
        print (currentScene); 
    }
    
    void Update()
    {
        // When pressing B, return to Main Menu VVV 
        // PLEASE check if there's a gamepad connected before trying to access it... i got 999+ errors ._.
        if (Gamepad.all.Count > 0 && Gamepad.current.buttonEast.wasPressedThisFrame && SceneManager.GetActiveScene().name == "Extras") 
        {
            Destroy(GameObject.FindGameObjectWithTag("CharacterCanvas"));
            StartCoroutine(Transition()); 
        }
        
        // In case a player clicks off the buttons, set the default button to Start. (This is for controller support) 
        // if (EventSystem.current.currentSelectedGameObject == null && SceneManager.GetActiveScene().name == "Main Menu BETTER")
        // {
        //     EventSystem.current.SetSelectedGameObject(StartButton); 
        // }
    } 

    public void FadeIn()
    {
        StartCoroutine(Transition()); 
        
        Debug.Log("Fade In"); 
    }

    // I cant test scene transitions without access to at least 2 controllers lol
    // void Update()
    // {
    //     if (Keyboard.current.spaceKey.wasPressedThisFrame)
    //     {
    //         Debug.Log("transition test that doesn't work");
    //         Transition();
    //     }
    // }

    // Enumerator needs to be public to be accessed from 'ExtrasManager'- 
    private IEnumerator Transition() 
    {
        animator.Play("Fade In"); 
        yield return new WaitForSeconds(0.8f); 
        
        if(!_levelLoaded)
        {
            _levelLoaded = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
        //if loaded stop 
        
        // Load Main Menu from Extras if B is pressed VVV 
        Scene currentScene = SceneManager.GetActiveScene(); 
        if (currentScene.name == "Extras") 
        {
            SceneManager.LoadScene("Main Menu BETTER"); 
        }
        
        Debug.Log("Transition"); 
    }
} 
