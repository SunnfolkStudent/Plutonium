using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 
using UnityEngine.UI;

public class BetterMenuManager : MonoBehaviour
{
    
    
    // private float timer = 0f; 
    // public float secondsBeforeTransitionIsFinishedThisNameIsTooLongGreenGaster = 2f; 

    public EventSystem eventSystem;

    // If the Timer is less than... *the* variable... create a number that counts up every frame 
    // and works the same no matter the framerate VVV 

    void Update()
    {
        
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
    }

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Quit Pressed");
    }

    public void Settings()
    { 
        // Starts the Enumerator code / 'SettingsPressed' function- 
        StartCoroutine(SettingsPressed()); 
    }

    public void Extras() 
    {
        StartCoroutine(ExtrasPressed()); 
    }

    private IEnumerator SettingsPressed()
    {
        yield return new WaitForSeconds(1.8f); 
        
        Debug.Log("Seconds Waited (Settings)");
        
        SceneManager.LoadScene("Settings"); 
    }

    private IEnumerator ExtrasPressed()
    {
        yield return new WaitForSeconds(1.8f); 
        
        Debug.Log("Seconds Waited (Extras)"); 
        
        SceneManager.LoadScene("Extras"); 
    }
    
    private IEnumerator StartPressed() 
    { 
        yield return new WaitForSeconds(1.8f); 
        
        Debug.Log("Seconds Waited (Extras)"); 
        
        SceneManager.LoadScene("Character Selection"); 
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

