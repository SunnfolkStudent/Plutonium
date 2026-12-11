using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{
    [SerializeField] public List<Gamepad> PlayerPads = new List<Gamepad>();
    public AnimatorController[] playerPrefabs = {null, null, null, null};

    private List<GameObject> selectors;
    public int playerCount;

    public GameObject selectorPrefab;
    public RectTransform[] selectSpawnPoints;

    public static PlayerManager instance;
    private bool _levelLoaded;

    public Canvas canvas;

    public string CharacterSelect;
    private string currentScene;

    private void Start()
    {
        currentScene = SceneManager.GetActiveScene().name;
        DontDestroyOnLoad(this.gameObject);
        
        if (instance == null)
        { instance = this; }
        else
        { Destroy(this.gameObject); }
    }

    private void Update()
    {
        if (currentScene != null && currentScene != SceneManager.GetActiveScene().name)
        {
            currentScene = SceneManager.GetActiveScene().name;
        }
        
        if (PlayerPads != null && playerCount >= 2 && ( PlayerPads.Count == if2Players()))
        {
            if (PlayerPads[0].startButton.wasPressedThisFrame)
            {
                TryGetComponent(out PlayerInputManager playerInputManager);
                Destroy(playerInputManager);
                
                if(!_levelLoaded)
                {
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
                    _levelLoaded = true;
                }
            }
        }

        int if2Players()
        {
            var amount = 0;
            foreach (var anim in playerPrefabs)
            {
                if (anim)
                {
                    amount++;
                }
            }
            return amount;
        }

        if (currentScene != CharacterSelect) return;
        
        if (PlayerPads != null)print("PlayerCOunt " + PlayerPads.Count);
        if (playerCount >= 4) return;
        
        
        foreach (var gamepad in Gamepad.all)
        {
            if (PlayerPads.Contains(gamepad)) return;
            if (!gamepad.buttonSouth.wasPressedThisFrame) continue;
            
            var clone = PlayerInput.Instantiate(selectorPrefab, pairWithDevice: gamepad);
            clone.transform.SetParent(canvas.transform);
            clone.transform.localScale = new Vector3(0.3f, 0.3f, 1);
            clone.gameObject.transform.position = selectSpawnPoints[playerCount].position;
            
            playerCount++;
            PlayerPads.Add(gamepad);
        }

        
    }

    public void SetPrefab(AnimatorController prefab, Gamepad pad)
    {
        for (int i = 0; i < PlayerPads.Count; i++)
        {
            if (PlayerPads[i] == pad)
            {
                playerPrefabs[i] = prefab;
            }
        }
    }
}