using UnityEngine;
using UnityEngine.EventSystems;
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
    
    public GameObject quittingButton;

    public GameObject replacedObject; 
    
    public GameObject quitObject; 
    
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
        
        // WORKS VVV 
        if (EventSystem.current.currentSelectedGameObject == quittingButton)
        {
            Instantiate(replacedObject, new Vector3(-6.65f, 0f, 0f), quittingButton.transform.rotation); 
            quitObject.SetActive(false);
            
            Debug.Log("Quit Selected"); 
        }
        
        if (EventSystem.current.currentSelectedGameObject != quittingButton)
        {
            // Instantiate(replacedObject, new Vector3(-6.65f, 0f, 0f), quittingButton.transform.rotation); 
            quitObject.SetActive(true);
        }
        
        switch (_currentButton) 
        {
            case 0 : quitObject.SetActive (false); break; 
        }
        
    }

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
    
    public void Credits()
    {
        
    }
    
}
