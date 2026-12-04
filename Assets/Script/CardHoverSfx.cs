using UnityEngine;
using UnityEngine.EventSystems;

public class CardHoverSfx : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private AudioClip hoverClip;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (hoverClip == null) return;
        AudioSource.PlayClipAtPoint(hoverClip, Camera.main.transform.position, volume);
    }
}