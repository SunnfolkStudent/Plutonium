using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterSelectInstantiater : MonoBehaviour
{
    private InputManager _input;
    public GameObject _spawnerPrefab;
    private float allY = -3.45f;
    private bool oneIsAvailable = true;
    private float onePosition = -4.5f;
    private bool twoIsAvailable = true;
    private float twoPosition = -1.5f;
    private bool threeIsAvailable = true;
    private float  threePosition = 1.5f;
    private bool fourIsAvailable = true;
    private float fourPosition = 4.5f;
    private PlayerInput playerInput;


    public void Awake()
    {
        _input = GetComponent<InputManager>();
        playerInput = GetComponent<PlayerInput>();
    }
    public void Update()
    {
        if (_input.InteractPressed)
        {
            //check if the selected character is avalible
                // prefered behavious on unavalible, Greyed out
            //if avalible switch sprite to selected sprite and set character as unselectable
            
            if (oneIsAvailable)
            {
                Instantiate(_spawnerPrefab, new Vector3(onePosition, allY, 0),  Quaternion.identity);
                Debug.Log($"player 1 prefab: {_spawnerPrefab}");
                oneIsAvailable = false;
            }
            else if (twoIsAvailable)
            {
                Instantiate(_spawnerPrefab, new Vector3(twoPosition, allY, 0),  Quaternion.identity);
                Debug.Log($"player 2 prefab: {_spawnerPrefab}");
                twoIsAvailable = false;
            }
            else if (threeIsAvailable)
            {
                Instantiate(_spawnerPrefab, new Vector3(threePosition, allY, 0),  Quaternion.identity);
                threeIsAvailable = false;
            }
            else if (fourIsAvailable)
            {
                Instantiate(_spawnerPrefab, new Vector3(fourPosition, allY, 0),  Quaternion.identity);
                fourIsAvailable = false;
            }
        }
    }
}
