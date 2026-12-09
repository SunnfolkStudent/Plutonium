using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 
using UnityEngine.UI; 

public class BetterMenuManager : MonoBehaviour
{
    private float timer = 0f; 
    public float secondsBeforeTransitionIsFinishedThisNameIsTooLongGreenGaster = 2f; 
    
    public EventSystem eventSystem; 
    
    // If the Timer is less than... *the* variable... create a number that counts up every frame 
    // and works the same no matter the framerate VVV 
    void Update() 
    { 
        if (timer < secondsBeforeTransitionIsFinishedThisNameIsTooLongGreenGaster) 
        { 
            timer = timer + Time.deltaTime; 
        } 
        else 
        { 
            Debug.Log("2 Seconds Passed"); 
            timer = 0f; 
        } 

        // if (EventSystem.current.currentSelectedGameObject == *Make Public Game Object*) 
        // {
        //     
        // }
    } 
                                          //----------------------------// 
                                         // --- Button Functions ----- // 
                                        //----------------------------// 
    public void StartGame() 
    {
        
    }
    
    public void QuitGame() 
    {
        Application.Quit(); 
        
        Debug.Log("Quit Pressed"); 
    }
    
    public void Settings() 
    {
        
    }
    
    public void Extras() 
    {
        
    }
}
