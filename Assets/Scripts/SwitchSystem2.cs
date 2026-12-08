using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 

public class SwitchSystem2 : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.eKey.wasPressedThisFrame || Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene("Marie 1");
        }
    }
}
