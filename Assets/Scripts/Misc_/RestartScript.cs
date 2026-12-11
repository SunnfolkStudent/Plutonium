using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 

public class RestartScript : MonoBehaviour
{
    //private InputManager inputManager; 
    
    void Update()
    {
        if (Gamepad.current.buttonNorth.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
        }
    }
}
