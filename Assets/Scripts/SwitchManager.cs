using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 

public class SwitchManager : MonoBehaviour
{
    
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Marie 2");
        }
    }
    
}
