using UnityEngine;

[CreateAssetMenu(fileName = "new Character", menuName = "Characters/CharacterData")]
public class CharacterData : ScriptableObject
{
    public Sprite selectionHighlightSprite;
    public Sprite selectionSelectedSprite;
    public RuntimeAnimatorController characterAnimator;
    public bool selected;
}
