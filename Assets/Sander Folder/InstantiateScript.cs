// using System; 
// using UnityEngine; 
// using UnityEngine.InputSystem; 
//
// public class InstantiateScript : MonoBehaviour 
// {
//     [SerializeField] private GameObject[] playerPrefabs; 
//     
//     private int _currentArrayNumber; 
//     private GameObject _object; 
//
//     private void Update() 
//     {
//         if (Keyboard.current.eKey.wasPressedThisFrame) 
//         {
//             Destroy(_object); 
//             _currentArrayNumber++; 
//             
//             if(_currentArrayNumber > playerPrefabs.Length) 
//             { 
//                 _currentArrayNumber = 0; 
//             } 
//
//             _object = Instantiate(playerPrefabs[_currentArrayNumber]); 
//         }
//
//         if (Keyboard.current.qKey.wasPressedThisFrame)
//         {
//             Destroy(_object);
//             
//             _currentArrayNumber--; 
//             if(_currentArrayNumber < playerPrefabs.Length)
//             {
//                 _currentArrayNumber = playerPrefabs.Length; 
//             }
//
//             _object = Instantiate(playerPrefabs[_currentArrayNumber]); 
//         }    
//     }
// }
