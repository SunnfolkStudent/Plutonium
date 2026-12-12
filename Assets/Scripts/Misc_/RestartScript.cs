using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 

public class RestartScript : MonoBehaviour
{
    //private InputManager inputManager; 
    private bool isGamepadWarningGiven = false;
    
    void Update()
    {
        if (!isGamepadWarningGiven && Gamepad.all.Count > 0)
        {
            Debug.LogWarning("No gamepad connected");
            isGamepadWarningGiven = true;
        }

        if (Gamepad.all.Count > 0 && Gamepad.current.buttonNorth.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
        }
    }
}
