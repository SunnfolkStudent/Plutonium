using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class BetterMenuManager : MonoBehaviour
{
    private InputManager inputManager;
    
    // private float timer = 0f; 
    // public float secondsBeforeTransitionIsFinishedThisNameIsTooLongGreenGaster = 2f; 

    public EventSystem eventSystem;

    // If the Timer is less than... *the* variable... create a number that counts up every frame 
    // and works the same no matter the framerate VVV 

    void Update()
    {
        // if (Gamepad.current.buttonEast.wasPressedThisFrame || )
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
        // Initialize (load) all FMOD banks
        FMODUnity.RuntimeManager.LoadBank("Master", true);
        // sfx press button start
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/menu/menu_button_confirm"));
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
        Debug.Log("Settings Pressed"); 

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
        yield return new WaitForSeconds(1f); 
        
        Debug.Log("Seconds Waited (Settings)");
        
        SceneManager.LoadScene("Settings"); 
    }

    private IEnumerator ExtrasPressed()
    {
        yield return new WaitForSeconds(1f); 
        
        Debug.Log("Seconds Waited (Extras)"); 
        
        SceneManager.LoadScene("Extras"); 
    }
}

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