using UnityEngine;
using UnityEngine.InputSystem;

public class AnimationScript : MonoBehaviour
{
    private InputManager _inputManager; // Reference the Input Manager to use "DashPressed" 
    public Animator animator; // Be able to reference the Animator Component in the Inspector 
    [SerializeField] private int _currentCharacterIndex; // Variable for telling which character is currently selected 

    // Give the 'InputManager' Script to the Game Object - 
    void Start()
    {
        _inputManager = GetComponent<InputManager>();
        animator.SetTrigger("Blank");
    }
    
    void Update()
    {
        //Changes the value of the Index and checks if its withing the range
        if (Keyboard.current.eKey.wasPressedThisFrame)
        { 
            _currentCharacterIndex++;
            if (_currentCharacterIndex > 3) _currentCharacterIndex = 0; 
        } 
        else if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            _currentCharacterIndex--;
            if (_currentCharacterIndex < 0) _currentCharacterIndex = 3;
        }
        
        // "Glorified If-Statement" - Make each case occur spesifically when 
        // the _currentCharacterIndex is set to a spesific value 
        //only triggers an animation clip based on the index
        switch (_currentCharacterIndex) 
        { 
            case 0 : animator.SetTrigger("Red"); break; 
            case 1 : animator.SetTrigger("Green"); break; 
            case 2 : animator.SetTrigger("Blue"); break; 
            case 3 : animator.SetTrigger("Yellow"); break; 
                    
            default: Debug.Log($"Character {_currentCharacterIndex} not found"); 
                _currentCharacterIndex = 0; break; 
        } 
    }
}
