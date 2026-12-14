using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{ 
    private Animator animator;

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
    }

    void Start()
    {
        animator.Play("Fade Out");
        _levelLoaded = false;
    }

    public void FadeIn()
    {
        StartCoroutine(Transition());
    }

    private IEnumerator Transition() 
    {
        animator.Play("Fade In"); 
        yield return new WaitForSeconds(1.8f); 
        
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
            Debug.Log("B Pressed"); 
            SceneManager.LoadScene("Main Menu BETTER"); 
        }
    }
        void Update() 
        {
            if (Gamepad.current.buttonEast.wasPressedThisFrame || Keyboard.current.bKey.wasPressedThisFrame) 
            {
                StartCoroutine(Transition()); 
            }
        } 
} 
