using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MenuBackground : MonoBehaviour
{
    [System.Serializable]
    public class Layer
    {
        public RectTransform rect;

        [Tooltip("Seberapa jauh layer bergeser mengikuti mouse (piksel). Makin dekat ke kamera, makin besar. 0 = diam.")]
        public float mouseShift = 10f;

        [Tooltip("Cahaya berdenyut: 0 = mati, 0.15 = halus. Untuk layer cahaya lampu.")]
        [Range(0f, 0.5f)] public float pulse = 0f;

        [Tooltip("Kecepatan denyut cahaya.")]
        public float pulseSpeed = 1.2f;

        [HideInInspector] public Vector2 basePos;
        [HideInInspector] public Graphic graphic;
        [HideInInspector] public float baseAlpha;
    }

    [SerializeField] private Layer[] layers;

    [Tooltip("Skala tiap layer supaya tepinya tidak kelihatan saat bergeser.")]
    [SerializeField] private float layerScale = 1.08f;

    [Tooltip("Makin besar, makin cepat layer mengikuti mouse.")]
    [SerializeField] private float smooth = 4f;

    private Vector2 current;

    private void Awake()
    {
        FitLayers();

        foreach (Layer l in layers)
        {
            if (l.rect == null) continue;
            l.basePos = l.rect.anchoredPosition;
            l.graphic = l.rect.GetComponent<Graphic>();
            if (l.graphic != null) l.baseAlpha = l.graphic.color.a;
        }
    }

    // Membuat Background dan semua layer menutupi seluruh Canvas (ukuran sesuai layar).
    // Bisa dijalankan di Editor: klik titik tiga (...) di komponen ini lalu pilih "Fit Layers".
    [ContextMenu("Fit Layers")]
    private void FitLayers()
    {
        Stretch(transform as RectTransform, 1f);
        foreach (Layer l in layers)
            if (l.rect != null) Stretch(l.rect, layerScale);
    }

    private static void Stretch(RectTransform rt, float scale)
    {
        if (rt == null) return;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        rt.localScale = new Vector3(scale, scale, 1f);
    }

    private void Update()
    {
        // posisi mouse dinormalisasi: -1 (kiri/bawah) sampai 1 (kanan/atas)
        Vector2 m = GetMouse();
        Vector2 target = new Vector2(
            Mathf.Clamp((m.x / Screen.width - 0.5f) * 2f, -1f, 1f),
            Mathf.Clamp((m.y / Screen.height - 0.5f) * 2f, -1f, 1f));

        float dt = Time.unscaledDeltaTime;
        current = Vector2.Lerp(current, target, 1f - Mathf.Exp(-smooth * dt));

        foreach (Layer l in layers)
        {
            if (l.rect == null) continue;

            // geser berlawanan arah kursor
            l.rect.anchoredPosition = l.basePos - current * l.mouseShift;

            // cahaya lampu berdenyut pelan
            if (l.graphic != null && l.pulse > 0f)
            {
                float wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * l.pulseSpeed);
                Color c = l.graphic.color;
                c.a = l.baseAlpha * (1f - l.pulse * wave);
                l.graphic.color = c;
            }
        }
    }

    private Vector2 GetMouse()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        return Mouse.current.position.ReadValue();
#else
        return Input.mousePosition;
#endif
    }
}