using UnityEngine;
using UnityEngine.EventSystems;

// Efek membesar saat di-hover dan mengecil saat ditekan. Pasang di tombol IYA dan TIDAK.
public class PopHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float pressScale = 0.94f;
    [SerializeField] private float speed = 14f;

    private Vector3 baseScale;
    private bool hovered;
    private bool pressed;

    private void Awake() { baseScale = transform.localScale; }

    private void OnDisable()
    {
        hovered = false;
        pressed = false;
        transform.localScale = baseScale;
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; }
    public void OnPointerExit(PointerEventData e)  { hovered = false; pressed = false; }
    public void OnPointerDown(PointerEventData e)  { pressed = true; }
    public void OnPointerUp(PointerEventData e)    { pressed = false; }

    private void Update()
    {
        float target = pressed ? pressScale : (hovered ? hoverScale : 1f);
        float s = Mathf.Lerp(transform.localScale.x / baseScale.x, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        transform.localScale = baseScale * s;
    }
}
