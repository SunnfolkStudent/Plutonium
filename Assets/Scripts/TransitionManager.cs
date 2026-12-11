using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{ 
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>(); 
    }

    void Start()
    {
        animator.Play("Fade Out");
    }
    
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            animator.Play("Fade In"); 
            
            StartCoroutine(Transition()); 
            
            Debug.Log("SpaceKeyPressed"); 
        }
    }

    private IEnumerator Transition() 
    {
        yield return new WaitForSeconds(0.5f); 
        
        SceneManager.LoadScene("Main Menu"); 
    }
}
