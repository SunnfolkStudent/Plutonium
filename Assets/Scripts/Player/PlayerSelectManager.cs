using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class PlayerSelectManager : MonoBehaviour
{
    [SerializeField] public List<Gamepad> PlayerGamepads = new List<Gamepad>();
    public CharacterData[] selectedCharacters = {null, null, null, null};
    public CharacterData[] characterList;
    
    public int playerCount;

    public GameObject selectorPrefab;
    public RectTransform[] selectSpawnPoints;

    public static PlayerSelectManager instance;
    private bool _levelLoaded;

    public Canvas canvas;

    public string CharacterSelect;
    private string currentScene;

    
    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);
        
        if (instance == null)
        { instance = this; }
        else
        { Destroy(this.gameObject); }
    }

    private void Update()
    {
        
        //game start script
        //check if selected characters count matches active players
        if (PlayerGamepads != null && playerCount >= 2 && ( PlayerGamepads.Count == SelectedCharacterCount()))
        {
            if (PlayerGamepads[0].startButton.wasPressedThisFrame)
            {
                //gets playerinput manager in its own script and destroys it
                //guessing so that player 0 gets its inputs enabled?
                TryGetComponent(out PlayerSpawner playerInputManager);
                Destroy(playerInputManager);
                
                if(!_levelLoaded)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                    _levelLoaded = true;
                }
            }
        }

        if (SceneManager.GetActiveScene().name != CharacterSelect) return;
        
        if (PlayerGamepads != null)print("PlayerCount " + PlayerGamepads.Count);
        if (playerCount >= 4) return;
        
        
        //spawns the player selector object and binds it to the players controller
        foreach (var gamepad in Gamepad.all)
        {
            if (PlayerGamepads.Contains(gamepad)) return;
            if (!gamepad.buttonSouth.wasPressedThisFrame) continue;
            
            var clone = PlayerInput.Instantiate(selectorPrefab, pairWithDevice: gamepad);
            clone.transform.SetParent(canvas.transform);
            clone.transform.localScale = new Vector3(0.3f, 0.3f, 1);
            clone.gameObject.transform.position = selectSpawnPoints[playerCount].position;
            
            playerCount++;
            PlayerGamepads.Add(gamepad);
        }

        
    }
    
    
    public void SetPrefab(CharacterData prefab, Gamepad pad)
    {
        for (int i = 0; i < PlayerGamepads.Count; i++)
        {
            if (PlayerGamepads[i] == pad) selectedCharacters[i] = prefab;
        }
    }
    
    //updates selected player count based on animators, why animators????????
    int SelectedCharacterCount()
    {
        var amount = 0;
        foreach (var anim in selectedCharacters)
        {
            if (anim) amount++;
        }
        return amount;
    }

    //clears the player controller list and reset all characters to be unselected when this script is disabled
    private void OnDisable()
    {
        PlayerGamepads.Clear();
        foreach (var character in characterList)
        {
            character.selected = false;
        }
    }
}