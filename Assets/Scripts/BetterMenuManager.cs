using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class BetterMenuManager : MonoBehaviour
{
    private Animator animator;

    public GameObject brokenSettingsButton;
    public GameObject frownyFace; 

    public EventSystem eventSystem; 

    private void Awake()
    {
        // update dynamic menu music: deactivate character select layer
        MusicHandler.SetMenuBGMLayer(4, 0f);
    }

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    //     // if (EventSystem.current.currentSelectedGameObject == *Make Public Game Object*) 
    //     // {
    //     //     
    //     // }
 
                                           //----------------------------// 
                                          // --- Button Functions ----- // 
                                         //----------------------------// 
    
    public void StartGame()
    {
        StartCoroutine(StartPressed()); 

        // Initialize (load) all FMOD banks
        FMODUnity.RuntimeManager.LoadBank("Master", true);
        // sfx press button start
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/menu/menu_button_confirm"));
    }

    public void MainMenu()
    {
        //back to main menu (while still in game)
        SceneManager.LoadScene(0);
        Destroy(GameObject.FindGameObjectWithTag("CharacterCanvas"));
        
        // sfx press button
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/menu/menu_button_focus"));
    }

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Quit Pressed");

        // sfx press button
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/menu/menu_button_focus"));
    }

    public void Settings()
    {
        // sfx press button
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/menu/menu_button_focus"));
        
        // Starts the Enumerator code / 'SettingsPressed' function- 
        StartCoroutine(SettingsPressed()); 
    }

    public void Extras() 
    {
        // sfx press button
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/menu/menu_button_focus"));

        StartCoroutine(ExtrasPressed()); 
    }

    private IEnumerator SettingsPressed()
    {
        Instantiate(frownyFace, new Vector3(2.0f, 0, 0), Quaternion.identity);  
        
        // SETTINGS CURRENTLY UNDER CONSTRUCTION 
        
        // animator.Play("Fade In"); 
        //
        // yield return new WaitForSeconds(1.8f); 
        //
        // Debug.Log("Seconds Waited (Settings)");
        //
        // SceneManager.LoadScene("Settings"); 
        
        yield break; 
    }

    private IEnumerator ExtrasPressed()
    {
        animator.Play("Fade In"); 
        
        yield return new WaitForSeconds(0.8f); 
        
        Debug.Log("Seconds Waited (Extras)"); 
        
        SceneManager.LoadScene("Extras"); 
    }
    
    private IEnumerator StartPressed() 
    { 
        animator.Play("Fade In"); 
        
        yield return new WaitForSeconds(1.8f); 
        
        Debug.Log("Seconds Waited (Extras)"); 
        
        SceneManager.LoadScene(1); 
    } 
} 

// private float timer = 0f; 
// public float secondsBeforeTransitionIsFinishedThisNameIsTooLongGreenGaster = 2f; 
// 
// {
//     if (timer < secondsBeforeTransitionIsFinishedThisNameIsTooLongGreenGaster)
//     {
//         timer = timer + Time.deltaTime;
//     }
//     else
//     {
//         Debug.Log("2 Seconds Passed");
//         timer = 0f;
//     }   
// }