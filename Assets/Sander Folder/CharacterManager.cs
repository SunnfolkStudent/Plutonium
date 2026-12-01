using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class CharacterManager : MonoBehaviour
{
    // Reference Character Database, and makes it into a variable - VVV
    public CharacterDatabase characterDB;


    public TMP_Text nameText;
    public SpriteRenderer artworkSprite;


    private int selectedOption = 0;
  
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateCharacter(selectedOption);
    }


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
        artworkSprite.sprite = character.characterSprite;
        nameText.text = character.characterName;
    }
} 
