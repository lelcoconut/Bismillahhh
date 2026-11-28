using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSFXBack : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioManager.instance.MainkanHover();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.instance.MainkanBack();
    }
}