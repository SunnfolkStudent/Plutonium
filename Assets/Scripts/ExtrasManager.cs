using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 

public class ExtrasManager : MonoBehaviour 

{ 
    private TransitionManager transitionManager; 
    private Animator animator; 

    private void Start()
    {
        transitionManager = GetComponent<TransitionManager>(); 
        animator = GetComponent<Animator>(); 
    }

    // Update is called once per frame
    void Update()
    { 
        // if (SceneManager.GetActiveScene().name == "Extras")
        // {
        //     BackButton(); 
        // }
    }

    public void BackButton()
    { 
        Debug.Log("Back Button");

        StartCoroutine(BackButtonPressed()); 
    }

    private IEnumerator BackButtonPressed() 
    { 
        Debug.Log("Back Button Pressed"); 
        
        animator.Play("Fade In"); 
        yield return new WaitForSeconds(0.8f); 
        
        Debug.Log("Seconds Waited-");
        
        SceneManager.LoadScene("Main Menu BETTER"); 
    } 
    
    // public void NextCharacter()
    // {
    //     selectedOption++; 
    //   
    //     // "characterDB.characterCount" uses the variable reference to the CharacterDatabase 
    //     // script, and refers to the "characterCount" variable within that script. 
    //     if (selectedOption >= characterDB.characterCount)
    //     {
    //         selectedOption = 0;
    //     }
    //   
    //     UpdateCharacter(selectedOption);
    // }
    //
    //
    // public void BackOption()
    // {
    //     selectedOption--;
    //   
    //     if (selectedOption < 0) 
    //     { 
    //         selectedOption = characterDB.characterCount - 1; 
    //     } 
    //     
    //     UpdateCharacter(selectedOption); 
    // } 
} 
