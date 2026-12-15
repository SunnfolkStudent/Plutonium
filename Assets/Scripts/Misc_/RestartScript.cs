using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement; 

public class RestartScript : MonoBehaviour
{
    //private InputManager inputManager; 
    private bool isGamepadWarningGiven = false;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (!isGamepadWarningGiven && Gamepad.all.Count > 0)
        {
            Debug.LogWarning("No gamepad connected");
            isGamepadWarningGiven = true;
        }

        if (Gamepad.all.Count > 0 && Gamepad.current.leftShoulder.wasPressedThisFrame)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
        }
    }
}
