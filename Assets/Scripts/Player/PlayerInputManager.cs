using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;

    private PlayerInputManager _input;
    public int maxPlayers;
    
    public SerializedDictionary<Gamepad, PlayerInput> playerInputs;

    private void Awake()
    {
        _input = GetComponent<PlayerInputManager>();
    }

    private void Update()
    {
        if (playerInputs.Count >= maxPlayers) return;
        
        foreach (var gamePad in Gamepad.all)
        {
            if (!playerInputs.ContainsKey(gamePad) && gamePad.buttonSouth.wasPressedThisFrame)
            {
                playerInputs.TryAdd(gamePad, PlayerInput.Instantiate(playerPrefab, pairWithDevice: gamePad));
               
            }
        }
    }
}
