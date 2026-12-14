using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSFXHandler : MonoBehaviour, ISelectHandler
{
    public void OnSelect(BaseEventData eventData)
    {
        FMODUnity.RuntimeManager.PlayOneShot(FMODUnity.RuntimeManager.PathToEventReference("event:/sfx/menu/menu_button_focus"));
    }
}