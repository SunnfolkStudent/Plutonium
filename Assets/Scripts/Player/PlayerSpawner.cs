using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Composites;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform[] spawnPoints;
    private Transform TempT;
    Vector3[] selectSpawns = new Vector3[4];
    private float ySpawn = -3.45f;
    
    public SerializedDictionary<Gamepad, PlayerInput> playerInputs;
    private int selectSpawnsNumber = 0;

    private void Start()
    {
        Shuffle();
        selectSpawns[0] = spawnPoints[0].position;
        selectSpawns[1] = spawnPoints[1].position;
        selectSpawns[2] = spawnPoints[2].position;
        selectSpawns[3] = spawnPoints[3].position;
        
        for (int i = 0; i < PlayerSelectManager.instance.PlayerGamepads.Count; i++)
        {
            var playerPads = PlayerSelectManager.instance.PlayerGamepads;
            if (!playerInputs.ContainsKey(playerPads[i]))
            {
                playerInputs.TryAdd(playerPads[i], PlayerInput.Instantiate(playerPrefab, pairWithDevice: playerPads[i]));
                var player = playerInputs[playerPads[i]].gameObject;
                player.TryGetComponent(out Animator anim);
                
                //rwarTODO: SET PLAYER POSITION
                
                anim = PlayerSelectManager.instance.selectedCharacters[i].characterAnimator;
                
                playerInputs[playerPads[i]].transform.position = selectSpawns[selectSpawnsNumber];
                selectSpawnsNumber++;
            }
        }
    }

    public void Shuffle()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        { 
            TempT = spawnPoints[i];
            int randomIndex = Random.Range(i, spawnPoints.Length);
            spawnPoints[i] = spawnPoints[randomIndex];
            spawnPoints[randomIndex] = TempT;
        }
    }
}
