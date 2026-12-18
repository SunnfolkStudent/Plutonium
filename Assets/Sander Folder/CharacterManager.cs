
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class CharacterManager : MonoBehaviour 
{
    // Reference Character Database, and makes it into a variable - VVV
    public CharacterDatabase characterDB; 


    public TMP_Text nameText;
    
    [Header("Sprite Renderers")]
    public SpriteRenderer artworkSprite1; 
    public SpriteRenderer artworkSprite2; 
    public SpriteRenderer artworkSprite3; 
    public SpriteRenderer artworkSprite4; 
    public SpriteRenderer artworkSprite5; 
    public SpriteRenderer artworkSprite6;
    public SpriteRenderer singularSprite; 
    


    private int selectedOption = 0; 
  
    void Start()
    {
        UpdateCharacter(selectedOption);
    }

    #region TEST AREA

    // TEST AREA VVV 

    void Update()
    
    {
        // if (Keyboard.current.eKey.wasPressedThisFrame)
        // {
        //     NextCharacter(); 
        // }
        // else if (Keyboard.current.qKey.wasPressedThisFrame)
        // { 
        //     BackOption(); 
        // }
        //
        // if (Gamepad.all.Count > 0 && Gamepad.current.leftStick.right.wasPressedThisFrame)
        // {
        //     NextCharacter(); 
        // }
        // else if (Gamepad.all.Count > 0 && Gamepad.current.leftStick.left.wasPressedThisFrame)
        // {
        //     BackOption(); 
        // }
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
        artworkSprite1.sprite = character.characterSprite1; 
        artworkSprite2.sprite = character.characterSprite2; 
        artworkSprite3.sprite = character.characterSprite3; 
        artworkSprite4.sprite = character.characterSprite4; 
        artworkSprite5.sprite = character.characterSprite5; 
        artworkSprite6.sprite = character.characterSprite6; 
        singularSprite.sprite = character.singularShowcase;
        
        nameText.text = character.characterName; 
    } 
} 

