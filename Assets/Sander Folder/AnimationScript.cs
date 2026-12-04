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
    }
    
    // 
    void Update()
    {
        // If the Dash Button Bind is pressed- 
        if (_inputManager.DashPressed) 
        { 
            // Increase the current character array by 1 (add 1) 
            _currentCharacterIndex++; 
            
            // "Glorified If-Statement" - Make each case occur spesifically when 
            // the _currentCharacterIndex is set to a spesific value 
            switch (_currentCharacterIndex) 
            { 
                case 0 : animator.SetTrigger("Blank"); break; 
                case 1 : animator.SetTrigger("Red"); break; 
                case 2 : animator.SetTrigger("Green"); break; 
                case 3 : animator.SetTrigger("Blue"); break; 
                case 4 : animator.SetTrigger("Yellow"); break; 
                case 5 : animator.SetTrigger("Blank"); 
                    _currentCharacterIndex = 0;
                    break; 
                default: Debug.Log($"Character {_currentCharacterIndex} not found"); 
                    _currentCharacterIndex = 0;
                    break; 
            } 
            
        }
    }
}
