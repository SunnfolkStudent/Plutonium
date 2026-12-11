using System;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterSelectorController : MonoBehaviour
{
    private static readonly int SelectIndex = Animator.StringToHash("SelectIndex");
    private static readonly int Selected = Animator.StringToHash("Selected");
    private Animator _animator;
    public int currentIndex;
    
    private int playerLength = 4;
    
    public AnimatorController[] selectPrefabs;
    
    private bool selecting;
    private Vector2 navigationDirection;
    private float previousDirection;
    
    private PlayerInput _playerInput;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _animator = GetComponent<Animator>();
    }

    private void Update()
    {
        _animator.SetFloat(SelectIndex, currentIndex);
        SetUIInput();

        print("previosDIr" + previousDirection);
        print("currentDIr" + navigationDirection);
      
        
        if ((int)previousDirection == 0 && navigationDirection.x > 0.2f)
        {
            currentIndex = (currentIndex + 1) % playerLength;
        }
        else if ((int)previousDirection == 0 && navigationDirection.x < -0.2f)
        {
            currentIndex = (currentIndex - 1 + playerLength) % playerLength;
        }
       
        if (selecting)
        {
            PlayerManager.instance.SetPrefab(selectPrefabs[currentIndex], _playerInput.GetDevice<Gamepad>());
            _animator.SetBool(Selected, true);
        }

        previousDirection = navigationDirection.x;
    }

    private void SetUIInput()
    {
        selecting = _playerInput.actions["Select"].WasPressedThisFrame();
        navigationDirection = _playerInput.actions["Navigate"].ReadValue<Vector2>();
        navigationDirection.y = 0;
        navigationDirection.x = Mathf.Round(navigationDirection.x);
    }
}