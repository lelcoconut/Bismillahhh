using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSFXBack : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.MainkanHover();
        }
        else if (SFXManager.instance != null)
        {
            SFXManager.instance.MainkanHover();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (AudioManager.instance != null)
        {
            AudioManager.instance.MainkanBack();
        }
        else if (SFXManager.instance != null)
        {
            SFXManager.instance.MainkanBack();
        }
    }
}