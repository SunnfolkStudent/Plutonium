using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 
using UnityEngine.UI; 

public class MainMenuManager : MonoBehaviour
{
    private float timer = 0f; 
    public float secondsBeforeTransitionIsFinishedThisNameIsTooLongGreenGaster = 2f;
    public EventSystem eventSystem; 
    
    // [Header("Buttons")]
    // public Button startButton; 
    // public Button quitButton; 
    // public Button settingsButton;
    // public Button creditsButton; 
    // public Button extrasButton;

    [SerializeField] private int _currentButton; 
    
    // [Header("Sprites")] 
    // public Sprite startSprite; 
    // public Sprite quitSprite; 
    // public Sprite settingsSprite; 
    // public Sprite extrasSprite; 
    
    // [Header("Renderers")] 
    // public CanvasRenderer startRenderer; 
    // public CanvasRenderer quitRenderer; 
    // public CanvasRenderer settingsRenderer; 
    // public CanvasRenderer extrasRenderer; 

    [Header("Actual 'Unseen' Buttons")]
    public GameObject actualStartButton; 
    public GameObject actualQuitButton; 
    public GameObject actualSettingsButton; 
    public GameObject actualExtrasButton; 

    [Header("Replaced Objects")] 
    public GameObject replacedStart; 
    public GameObject replacedQuit; 
    public GameObject replacedSettings; 
    public GameObject replacedExtras; 

    [Header("Button Objects")]
    public GameObject startObject; 
    public GameObject quitObject; 
    public GameObject settingsObject; 
    public GameObject extrasObject; 
    
    
    void Start() 
    {
        
    }
    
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
            Debug.Log("Success"); 
            timer = 0f; 
        }
        
        
        
        // ------------------------------- 
        
        // WORKS VVV 
        // if (EventSystem.current.currentSelectedGameObject == actualStartButton) 
        // {
        //     StartSelected(); 
        //     
        //     // Debug.Log("Start Selected"); 
        // }
        // else if (EventSystem.current.currentSelectedGameObject == actualQuitButton) 
        // {
        //     QuitSelected(); 
        // }
        // else if (EventSystem.current.currentSelectedGameObject == actualSettingsButton) 
        // {
        //     SettingsSelected();  
        // }
        // else if (EventSystem.current.currentSelectedGameObject == actualExtrasButton) 
        // {
        //     ExtrasSelected(); 
        // }
        
        // ------------------------------- 
        
        // if (EventSystem.current.currentSelectedGameObject != quittingButton) 
        // {
        //     QuitSelected(); 
        // }
        
        // if (Keyboard.current.eKey.wasPressedThisFrame)
        // {
            // _currentButton++; 
            //
            // switch (_currentButton) 
            // {
            //     case 0 : 
            //     
            //         startObject.SetActive (false); break; 
            //
            //     case 1 : 
            //     
            //         quitObject.SetActive (false); break;  
            //
            //     case 2 : 
            //     
            //         extrasObject.SetActive (false); break; 
            //
            //     case 3 : 
            //     
            //         settingsObject.SetActive (false); break; 
            //
            // }
        // }

        
        // if (Keyboard.current.yKey.wasPressedThisFrame)
        // {
        //     quitObject.GetComponent<CanvasRenderer>() = startRenderer; 
        // }
    }
    
    // public void StartSelected() 
    // {
    //     Instantiate(replacedStart, new Vector3(-6.51f, 1.52f, 0f), startObject.transform.rotation); 
    //     startObject.SetActive(false); 
    //     
    //     quitObject.SetActive(true); 
    //     settingsObject.SetActive(true); 
    //     extrasObject.SetActive(true); 
    //     
    //     Destroy(replacedQuit); 
    //     Destroy(replacedExtras); 
    //     Destroy(replacedSettings); 
    // }
    //
    // public void QuitSelected() 
    // {
    //     Instantiate(replacedQuit, new Vector3(-2.99f, 1.04f, 0f), quitObject.transform.rotation); 
    //     quitObject.SetActive(false); 
    //     
    //     startObject.SetActive(true); 
    //     settingsObject.SetActive(true); 
    //     extrasObject.SetActive(true); 
    //     
    //     Destroy(replacedStart); 
    //     Destroy(replacedSettings); 
    //     Destroy(extrasObject); 
    //
    //     Debug.Log("Start Replaced"); 
    // }
    //
    // public void SettingsSelected() 
    // {
    //     Instantiate(replacedSettings, new Vector3(-3f, -2.51f, 0f), settingsObject.transform.rotation); 
    //     settingsObject.SetActive(false); 
    //     
    //     quitObject.SetActive(true); 
    //     startObject.SetActive(true); 
    //     extrasObject.SetActive(true); 
    //     
    //     Destroy(replacedStart); 
    //     Destroy(replacedQuit); 
    //     Destroy(replacedExtras); 
    // }
    //
    // public void ExtrasSelected() 
    // {
    //     Instantiate(replacedExtras, new Vector3(-6.51f, 2f, 0f), extrasObject.transform.rotation); 
    //     extrasObject.SetActive(false); 
    //     
    //     quitObject.SetActive(true); 
    //     settingsObject.SetActive(true); 
    //     startObject.SetActive(true); 
    //     
    //     Destroy(replacedStart); 
    //     Destroy(replacedSettings); 
    //     Destroy(replacedQuit); 
    // }

                    // --- Button Functions --- // 
    
    public void StartGame() 
    {
        
    }
    
    public void QuitGame() 
    {
        
    }
    
    public void Settings() 
    {
        
    }
    
    public void Extras() 
    {
        
    }
}
