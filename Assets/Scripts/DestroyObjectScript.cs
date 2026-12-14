using UnityEngine; 

public class DestroyObjectScript : MonoBehaviour 
{ 
    GameObject[] activePlayers; 
    
    void Update() 
    { 
        activePlayers = GameObject.FindGameObjectsWithTag("Player"); 
        
        if (activePlayers.Length <= 2) 
        { 
            Destroy(gameObject); 
        } 
    } 
} 