using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class MenuButtonFX : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Masuk: tombol meluncur dari kiri")]
    [Tooltip("Jeda sebelum tombol ini muncul. Beri angka makin besar untuk tombol di bawahnya supaya muncul bergantian.")]
    [SerializeField] private float entranceDelay = 1.3f;
    [SerializeField] private float entranceDuration = 0.5f;
    [SerializeField] private float slideDistance = 120f;

    [Header("Hover: blok merah menyapu dari kiri")]
    [Tooltip("Aktifkan agar script ini membuat dan mengatur sendiri blok merah di belakang teks (menggantikan warna hover bawaan Button).")]
    [SerializeField] private bool takeOverBar = true;
    [SerializeField] private Color highlightColor = new Color(0.62f, 0.11f, 0.22f, 1f);
    [Tooltip("Teks bergeser ke kanan saat di-hover (piksel).")]
    [SerializeField] private float hoverShift = 18f;
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float hoverSpeed = 8f;

    [Header("Tekan")]
    [SerializeField] private float pressScale = 0.94f;

    [Header("Efek goyang tangan saat hover")]
    [SerializeField] private bool hoverBoil = true;
    [SerializeField] private float boilFps = 8f;
    [SerializeField] private float boilOffset = 1f;

    private RectTransform root;
    private RectTransform label;
    private RectTransform highlight;
    private CanvasGroup group;

    private Vector2 basePos;
    private Vector2 labelBasePos;
    private Vector3 labelBaseScale = Vector3.one;

    private float startTime;
    private float hoverT;
    private float pressT;
    private bool hovered;
    private bool pressed;

    private void Awake()
    {
        root = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        basePos = root.anchoredPosition;

        TMP_Text text = GetComponentInChildren<TMP_Text>();
        if (text != null)
        {
            label = text.rectTransform;
            labelBasePos = label.anchoredPosition;
            labelBaseScale = label.localScale;
        }

        if (takeOverBar)
        {
            // matikan warna hover bawaan Button supaya tidak bentrok dengan sapuan blok
            Button btn = GetComponent<Button>();
            if (btn != null)
            {
                btn.transition = Selectable.Transition.None;
                if (btn.targetGraphic != null)
                {
                    Color c = btn.targetGraphic.color;
                    c.a = 0f;                    // tetap bisa diklik walau transparan
                    btn.targetGraphic.color = c;
                }
            }
            CreateHighlight();
        }
    }

    private void CreateHighlight()
    {
        GameObject go = new GameObject("Highlight", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);
        go.transform.SetAsFirstSibling();     // di belakang teks

        highlight = (RectTransform)go.transform;
        highlight.pivot = new Vector2(0f, 0.5f);          // tumbuh dari kiri
        highlight.anchorMin = Vector2.zero;
        highlight.anchorMax = Vector2.one;
        highlight.offsetMin = Vector2.zero;
        highlight.offsetMax = Vector2.zero;
        highlight.localScale = new Vector3(0f, 1f, 1f);

        Image img = go.GetComponent<Image>();
        img.color = highlightColor;
        img.raycastTarget = false;
    }

    private void OnEnable()
    {
        startTime = Time.unscaledTime;
        hoverT = 0f;
        pressT = 0f;
        hovered = false;
        pressed = false;
        group.alpha = 0f;
        group.blocksRaycasts = false;
    }

    public void OnPointerEnter(PointerEventData e) { hovered = true; }
    public void OnPointerExit(PointerEventData e)  { hovered = false; pressed = false; }
    public void OnPointerDown(PointerEventData e)  { pressed = true; }
    public void OnPointerUp(PointerEventData e)    { pressed = false; }

    private void Update()
    {
        float dt = Time.unscaledDeltaTime;

        // ---------- masuk ----------
        float t = Mathf.Clamp01((Time.unscaledTime - startTime - entranceDelay) / entranceDuration);
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float e = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);   // membal sedikit

        group.alpha = Mathf.Clamp01(t * 3f);
        group.blocksRaycasts = t >= 1f;      // baru bisa diklik setelah selesai muncul
        root.anchoredPosition = basePos + new Vector2(-(1f - e) * slideDistance, 0f);

        // ---------- hover dan tekan ----------
        hoverT = Mathf.MoveTowards(hoverT, hovered ? 1f : 0f, hoverSpeed * dt);
        pressT = Mathf.MoveTowards(pressT, pressed ? 1f : 0f, 20f * dt);
        float h = Mathf.SmoothStep(0f, 1f, hoverT);

        if (highlight != null)
            highlight.localScale = new Vector3(h, 1f, 1f);

        if (label != null)
        {
            Vector2 offset = new Vector2(h * hoverShift, 0f);

            if (hoverBoil && h > 0.05f)
            {
                int step = Mathf.FloorToInt(Time.unscaledTime * boilFps);
                offset.x += Hash(step, 1) * boilOffset * h;
                offset.y += Hash(step, 2) * boilOffset * h;
            }

            label.anchoredPosition = labelBasePos + offset;
            label.localScale = labelBaseScale * Mathf.Lerp(1f, hoverScale, h) * Mathf.Lerp(1f, pressScale, pressT);
        }
    }

    private static float Hash(int step, int salt)
    {
        unchecked
        {
            int hsh = step * 73856093 ^ salt * 83492791;
            hsh = (hsh ^ (hsh >> 13)) * 1274126177;
            hsh ^= hsh >> 16;
            return ((hsh & 0xFFFF) / 65535f) * 2f - 1f;
        }
    }
}
