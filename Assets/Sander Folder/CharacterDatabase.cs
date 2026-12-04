using UnityEngine;


[CreateAssetMenu]
public class CharacterDatabase : ScriptableObject


{
    // References the Character Script. The '[]' is required as it's more than 1 character VVV - (Array)
    public Character[] character;


    public int characterCount 
    {
        // Returns the amount of characters VVV
        get { return character.Length; }
    }
  
    public Character GetCharacter(int index)
    {
        return character[index];
    }
}