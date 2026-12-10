using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Composites;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;

    private float xSpawn = -4.5f;
    private float ySpawn = -3.45f;
    private PlayerInputManager _input;
    public int maxplayers;
    public SerializedDictionary<Gamepad, PlayerInput> playerInputs;
    public Scene currentScene;

    private void Start()
    {
        currentScene = SceneManager.GetActiveScene();
    }
    private void Awake()
    {
        _input = GetComponent<PlayerInputManager>();
    }
    
    private void Update()
    {
        if (playerInputs.Count >= maxplayers) return;
        
        foreach (var gamePad in Gamepad.all)
        {
            if (!playerInputs.ContainsKey(gamePad) && gamePad.buttonSouth.wasPressedThisFrame)
            {
                if (currentScene.name == "odin test scene thingy")
                { 
                    playerInputs.TryAdd(gamePad, PlayerInput.Instantiate(playerPrefab, pairWithDevice: gamePad));
                    playerInputs[gamePad].transform.position = new Vector3(xSpawn, ySpawn, 0);
                    xSpawn += 3f;
                }
                else
                {
                    playerInputs.TryAdd(gamePad, PlayerInput.Instantiate(playerPrefab, pairWithDevice: gamePad));
                }
            }
        }
    }
}
