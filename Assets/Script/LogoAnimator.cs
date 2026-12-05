using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class LogoAnimator : MonoBehaviour
{
    [Header("Intro: logo muncul")]
    [SerializeField] private float startDelay = 0.4f;
    [SerializeField] private float introDuration = 0.8f;
    [Tooltip("Ukuran awal logo (1 = normal). Lebih besar = efek 'pop' lebih terasa.")]
    [SerializeField] private float startScale = 1.4f;
    [Tooltip("Jarak jatuh logo saat muncul (piksel).")]
    [SerializeField] private float dropDistance = 60f;

    [Header("Idle: gerak halus setelah muncul")]
    [SerializeField] private float floatAmplitude = 6f;
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float swayAngle = 1f;
    [SerializeField] private float swaySpeed = 1.1f;
    [Tooltip("Logo 'bernapas': membesar dan mengecil sangat halus. 0.015 = 1.5%.")]
    [SerializeField] private float breathe = 0.015f;

    [Header("Efek goyang tangan (seperti animasi gambar tangan)")]
    [SerializeField] private bool handDrawnBoil = true;
    [SerializeField] private float boilFps = 8f;
    [SerializeField] private float boilOffset = 1f;
    [SerializeField] private float boilRotation = 0.6f;

    [Header("Garis bawah (opsional)")]
    [Tooltip("Image tipis di bawah logo. Pivot X harus 0 supaya tumbuh dari kiri.")]
    [SerializeField] private RectTransform underline;
    [SerializeField] private float underlineDuration = 0.5f;

    private RectTransform rt;
    private CanvasGroup group;
    private Vector2 basePos;
    private Vector3 baseScale;
    private float startTime;

    private void Awake()
    {
        rt = (RectTransform)transform;
        group = GetComponent<CanvasGroup>();
        basePos = rt.anchoredPosition;
        baseScale = rt.localScale;
    }

    private void OnEnable()
    {
        Replay();
    }

    // Putar ulang animasi dari awal.
    public void Replay()
    {
        startTime = Time.unscaledTime;
        if (group != null) group.alpha = 0f;
        if (underline != null) underline.localScale = new Vector3(0f, 1f, 1f);
    }

    // Ganti gambar logo sekaligus memutar animasinya.
    public void SetLogo(Sprite newLogo)
    {
        Image img = GetComponent<Image>();
        if (img != null) img.sprite = newLogo;
        Replay();
    }

    private void Update()
    {
        float t = Time.unscaledTime - startTime - startDelay;
        float p = Mathf.Clamp01(t / introDuration);

        // easing 'back': melewati target sedikit lalu kembali (efek membal)
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        float e = 1f + c3 * Mathf.Pow(p - 1f, 3f) + c1 * Mathf.Pow(p - 1f, 2f);

        group.alpha = Mathf.Clamp01(p * 3f);

        float scale = Mathf.Lerp(startScale, 1f, e);
        Vector2 offset = new Vector2(0f, (1f - e) * dropDistance);
        float angle = 0f;

        // gerak halus setelah muncul (makin kuat seiring p mendekati 1)
        float now = Time.unscaledTime;
        offset.y += Mathf.Sin(now * floatSpeed) * floatAmplitude * p;
        angle += Mathf.Sin(now * swaySpeed) * swayAngle * p;
        scale *= 1f + Mathf.Sin(now * floatSpeed * 0.7f) * breathe * p;

        // efek goyang tangan: berubah patah-patah, bukan mulus
        if (handDrawnBoil)
        {
            int step = Mathf.FloorToInt(now * boilFps);
            offset.x += Hash(step, 1) * boilOffset * p;
            offset.y += Hash(step, 2) * boilOffset * p;
            angle += Hash(step, 3) * boilRotation * p;
        }

        rt.anchoredPosition = basePos + offset;
        rt.localScale = baseScale * scale;
        rt.localRotation = Quaternion.Euler(0f, 0f, angle);

        // garis bawah tumbuh dari kiri setelah logo selesai muncul
        if (underline != null)
        {
            float k = Mathf.Clamp01((t - introDuration) / underlineDuration);
            underline.localScale = new Vector3(1f - Mathf.Pow(1f - k, 3f), 1f, 1f);
        }
    }

    // angka acak tetap (hasil -1 sampai 1) untuk langkah tertentu
    private static float Hash(int step, int salt)
    {
        unchecked
        {
            int h = step * 73856093 ^ salt * 83492791;
            h = (h ^ (h >> 13)) * 1274126177;
            h ^= h >> 16;
            return ((h & 0xFFFF) / 65535f) * 2f - 1f;
        }
    }
}
