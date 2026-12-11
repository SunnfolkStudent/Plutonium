using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Composites;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    Vector3[] selectSpawns = new Vector3[4];
    private float ySpawn = -3.45f;
    
    public SerializedDictionary<Gamepad, PlayerInput> playerInputs;
    private int selectSpawnsNumber = 0;

    private void Start()
    {
        selectSpawns[0] = new Vector3(-4.5f, ySpawn, 0);
        selectSpawns[1] = new Vector3(-1.5f, ySpawn, 0);
        selectSpawns[2] = new Vector3(1.5f, ySpawn, 0);
        selectSpawns[3] = new Vector3(4.5f, ySpawn, 0);
        
        for (int i = 0; i < PlayerSelectManager.instance.PlayerGamepads.Count; i++)
        {
            var playerPads = PlayerSelectManager.instance.PlayerGamepads;
            if (!playerInputs.ContainsKey(playerPads[i]))
            {
                playerInputs.TryAdd(playerPads[i], PlayerInput.Instantiate(playerPrefab, pairWithDevice: playerPads[i]));
                var player = playerInputs[playerPads[i]].gameObject;
                player.TryGetComponent(out Animator anim);
                
                //rwarTODO: SET PLAYER POSITION
                
                anim.runtimeAnimatorController = PlayerSelectManager.instance.selectedCharacters[i].characterAnimator;
                
                playerInputs[playerPads[i]].transform.position = selectSpawns[selectSpawnsNumber];
                selectSpawnsNumber++;
            }
        }
    }
}
