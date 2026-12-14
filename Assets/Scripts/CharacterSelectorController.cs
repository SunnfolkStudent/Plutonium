using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class characterListelectorController : MonoBehaviour
{
    private static readonly int SelectIndex = Animator.StringToHash("SelectIndex");
    private static readonly int Selected = Animator.StringToHash("Selected");
    public int currentIndex;
    
    private int playerLength = 4;
    
    private Image _image;
    
    [SerializeField] private bool _selectTriggered;
    [SerializeField] private bool _deselectTriggered;
    [SerializeField] private bool _characterListelected;
    private Vector2 _navigationDirection;
    private float _previousDirection;
    
    private PlayerInput _playerInput;
    //assigning the manager purely to write less text, no functional difference from using the singleton
    private PlayerSelectManager _selectManager;

    private void Awake()
    {
        _characterListelected = false;
        _playerInput = GetComponent<PlayerInput>();
        _image = GetComponent<Image>();
        _selectManager = PlayerSelectManager.instance;
        UpdatecharacterListelection();
    }

    private void LateUpdate()
    {
        UpdateUIInput();
        if (_deselectTriggered)
        {
            print("lvl 1");
            _selectTriggered = false;
            _image.sprite = _selectManager.characterList[currentIndex].selectionHighlightSprite;
            _selectManager.characterList[currentIndex].selected = false;
            _characterListelected = false;

            // update dynamic menu music: deactivate the deselected character's layer
            MusicHandler.SetMenuBGMLayer(currentIndex, 0f);
        }
    }

    private void Update()
    {
        if (_characterListelected) return;
        UpdatecharacterListelection();
        UpdateUIInput();

        //print("previosDIr" + previousDirection);
        //print("currentDIr" + navigationDirection);
      
        //move left right
        if (!_selectTriggered)
        {
            if ((int)_previousDirection == 0 && _navigationDirection.x > 0.2f)
            {
                currentIndex = (currentIndex + 1) % _selectManager.characterList.Length;
            }
            else if ((int)_previousDirection == 0 && _navigationDirection.x < -0.2f)
            {
                currentIndex = (currentIndex - 1 + _selectManager.characterList.Length) % _selectManager.characterList.Length;
            }
        }

       
        if (_selectTriggered)
        {
            if (!_selectManager.characterList[currentIndex].selected)
            {
                _selectManager.SetPrefab(_selectManager.characterList[currentIndex], _playerInput.GetDevice<Gamepad>());
                _image.sprite = _selectManager.characterList[currentIndex].selectionSelectedSprite;
                _selectManager.characterList[currentIndex].selected = true;
                _characterListelected = true;
                
                // update dynamic menu music: activate the selected character's layer
                MusicHandler.SetMenuBGMLayer(currentIndex, 1f);
                // play the selected character's jingle
                MusicHandler.PlaySFXFromPath(MusicHandler.selectJingles[currentIndex]);
            }
        }
        

        _previousDirection = _navigationDirection.x;
    }

    private void UpdateUIInput()
    {
        _selectTriggered = _playerInput.actions["Select"].WasPressedThisFrame();
        _deselectTriggered =  _playerInput.actions["Deselect"].WasPressedThisFrame();
        _navigationDirection = _playerInput.actions["Navigate"].ReadValue<Vector2>();
        _navigationDirection.y = 0;
        _navigationDirection.x = Mathf.Round(_navigationDirection.x);
    }

    
    //new character select system, everything is stored in the "PlayerSelectManager" now,
    //set the player sprite by default to the players index and
    private void UpdatecharacterListelection()
    {
        _image.sprite = _selectManager.characterList[currentIndex].selectionHighlightSprite;
        _image.color = _selectManager.characterList[currentIndex].selected ? Color.gray3 : Color.white;
    }

    public void Deselected()
    {
        print("lvl 1");
        _selectTriggered = false;
        _image.sprite = _selectManager.characterList[currentIndex].selectionHighlightSprite;
        _selectManager.characterList[currentIndex].selected = false; 
        _characterListelected = false;
    }
}