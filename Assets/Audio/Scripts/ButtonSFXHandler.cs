using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSFXHandler : MonoBehaviour, ISelectHandler
{
    public void OnSelect(BaseEventData eventData)
    {
        MusicHandler.PlaySFX(EventReferenceDatabase.Instance.menu.Focus);
    }
}