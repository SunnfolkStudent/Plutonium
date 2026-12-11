using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PlayerSelect : MonoBehaviour
{ 
    public SerializedDictionary<Image, Animator> playersSelectable = new SerializedDictionary<Image, Animator>();

    public Image[] playersImages;
    public Animator[] playerAnimators;

    private void Awake()
    {
        for (int i = 0; i < playersImages.Length; i++)
        {
            playersSelectable.TryAdd(playersImages[i], playerAnimators[i]);
        }
    }
}