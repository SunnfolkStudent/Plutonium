
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class CharacterManager : MonoBehaviour 
{
    // Reference Character Database, and makes it into a variable - VVV
    public CharacterDatabase characterDB; 


    public TMP_Text nameText; 
    public SpriteRenderer artworkSprite; 


    private int selectedOption = 0; 
  
    void Start()
    {
        UpdateCharacter(selectedOption);
    }

    #region TEST AREA

    // TEST AREA VVV 

    void Update()
    
    {
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            NextCharacter(); 
        }
        else if (Keyboard.current.qKey.wasPressedThisFrame)
        { 
            BackOption(); 
        }
        
        
    }
    
    #endregion TEST AREA 
    
    public void NextCharacter()
    {
        selectedOption++; 
      
        // "characterDB.characterCount" uses the variable reference to the CharacterDatabase 
        // script, and refers to the "characterCount" variable within that script. 
        if (selectedOption >= characterDB.characterCount)
        {
            selectedOption = 0;
        }
      
        UpdateCharacter(selectedOption);
    }


    public void BackOption()
    {
        selectedOption--;
      
        if (selectedOption < 0) 
        { 
            selectedOption = characterDB.characterCount - 1; 
        } 
        
        UpdateCharacter(selectedOption); 
    } 
  
    private void UpdateCharacter(int selectedOption) 
    { 
        Character character = characterDB.GetCharacter(selectedOption); 
        artworkSprite.sprite = character.characterSprite1; 
        artworkSprite.sprite = character.characterSprite2; 
        artworkSprite.sprite = character.characterSprite3; 
        nameText.text = character.characterName; 
    } 
} 

