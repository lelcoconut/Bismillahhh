using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Mengatur pause menu bergaya kertas:
/// - Open()         : game berhenti, dimming fade in, kertas naik dari bawah + suara kertas
/// - ShowSettings() : kertas Setting maju ke depan, kertas utama mundur ke belakang + suara kertas
/// - ShowMain()     : kebalikan dari ShowSettings
/// - Close()        : kertas turun, dimming fade out, game lanjut
///
/// Semua animasi memakai unscaledDeltaTime supaya tetap jalan saat Time.timeScale = 0.
/// Posisi/rotasi/ukuran awal kedua kertas di scene dipakai sebagai "slot" depan dan belakang.
/// </summary>
public class PauseMenuController : MonoBehaviour
{
    [Header("Referensi UI")]
    [Tooltip("Objek 'Pause Background' (harus punya komponen Canvas Group)")]
    [SerializeField] private CanvasGroup dimmingGroup;
    [Tooltip("Objek 'Panel' yang membungkus kedua kertas")]
    [SerializeField] private GameObject panelRoot;
    [Tooltip("Kertas depan: Day / Continue / Setting / Exit")]
    [SerializeField] private RectTransform pageMain;
    [Tooltip("Kertas belakang: SFX / BGM")]
    [SerializeField] private RectTransform pageSettings;

    [Header("Suara Kertas")]
    [SerializeField] private AudioSource paperSource;
    [SerializeField] private AudioClip paperClip;

    [Header("Animasi")]
    [Tooltip("Jarak kertas dari posisi akhir saat berada di luar layar (satuan piksel Canvas)")]
    [SerializeField] private float slideDistance = 1200f;
    [SerializeField] private float openDuration = 0.45f;
    [SerializeField] private float closeDuration = 0.3f;
    [SerializeField] private float swapDuration = 0.35f;
    [Tooltip("Jeda kertas belakang saat muncul, supaya terasa bertumpuk")]
    [SerializeField] private float backPageDelay = 0.1f;
    [Tooltip("Kertas yang maju terangkat sedikit saat berpindah")]
    [SerializeField] private float swapLift = 60f;
    [SerializeField] private AnimationCurve ease = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Input")]
    [SerializeField] private bool allowEscapeKey = true;

    private struct PageSlot
    {
        public Vector2 position;
        public float rotationZ;
        public Vector3 scale;
    }

    private PageSlot frontSlot;
    private PageSlot backSlot;

    private bool isOpen;
    private bool isAnimating;
    private bool settingsInFront;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        // Ambil posisi awal kedua kertas sebagai slot depan dan belakang
        frontSlot = Capture(pageMain);
        backSlot = Capture(pageSettings);

        // Sembunyikan pause menu saat game dimulai
        dimmingGroup.alpha = 0f;
        dimmingGroup.gameObject.SetActive(false);
        panelRoot.SetActive(false);
    }

    private void Update()
    {
        if (!allowEscapeKey || !EscapePressed()) return;

        if (!isOpen) Open();
        else if (settingsInFront) ShowMain();
        else Close();
    }

    private void OnDestroy()
    {
        // Jaga-jaga: kalau scene berpindah saat sedang pause, jangan biarkan waktu tetap berhenti
        if (isOpen) Time.timeScale = previousTimeScale;
    }

    // ---------- Fungsi publik (sambungkan ke tombol lewat On Click) ----------

    public void Open()
    {
        if (isOpen || isAnimating) return;

        isOpen = true;
        settingsInFront = false;
        previousTimeScale = Time.timeScale > 0f ? Time.timeScale : 1f;
        Time.timeScale = 0f;

        // Kertas utama di depan, kertas Setting di belakang
        pageSettings.SetAsFirstSibling();
        pageMain.SetAsLastSibling();

        dimmingGroup.gameObject.SetActive(true);
        panelRoot.SetActive(true);

        PlayPaperSound();
        StartCoroutine(OpenRoutine());
    }

    public void Close()
    {
        if (!isOpen || isAnimating) return;
        StartCoroutine(CloseRoutine());
    }

    public void ShowSettings()
    {
        if (!isOpen || isAnimating || settingsInFront) return;
        StartCoroutine(SwapRoutine(pageSettings, pageMain, true));
    }

    public void ShowMain()
    {
        if (!isOpen || isAnimating || !settingsInFront) return;
        StartCoroutine(SwapRoutine(pageMain, pageSettings, false));
    }

    // ---------- Animasi ----------

    private IEnumerator OpenRoutine()
    {
        isAnimating = true;

        // Mulai dari bawah layar
        Vector2 mainStart = frontSlot.position + Vector2.down * slideDistance;
        Vector2 backStart = backSlot.position + Vector2.down * slideDistance;
        Place(pageMain, mainStart, frontSlot.rotationZ, frontSlot.scale);
        Place(pageSettings, backStart, backSlot.rotationZ, backSlot.scale);

        float total = openDuration + backPageDelay;
        float t = 0f;
        while (t < total)
        {
            t += Time.unscaledDeltaTime;

            float mainT = ease.Evaluate(Mathf.Clamp01(t / openDuration));
            float backT = ease.Evaluate(Mathf.Clamp01((t - backPageDelay) / openDuration));

            dimmingGroup.alpha = mainT;
            pageMain.anchoredPosition = Vector2.LerpUnclamped(mainStart, frontSlot.position, mainT);
            pageSettings.anchoredPosition = Vector2.LerpUnclamped(backStart, backSlot.position, backT);
            yield return null;
        }

        dimmingGroup.alpha = 1f;
        Place(pageMain, frontSlot.position, frontSlot.rotationZ, frontSlot.scale);
        Place(pageSettings, backSlot.position, backSlot.rotationZ, backSlot.scale);
        isAnimating = false;
    }

    private IEnumerator CloseRoutine()
    {
        isAnimating = true;
        PlayPaperSound();

        Vector2 mainFrom = pageMain.anchoredPosition;
        Vector2 backFrom = pageSettings.anchoredPosition;
        Vector2 mainTo = mainFrom + Vector2.down * slideDistance;
        Vector2 backTo = backFrom + Vector2.down * slideDistance;

        float t = 0f;
        while (t < closeDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = ease.Evaluate(Mathf.Clamp01(t / closeDuration));

            dimmingGroup.alpha = 1f - p;
            pageMain.anchoredPosition = Vector2.LerpUnclamped(mainFrom, mainTo, p);
            pageSettings.anchoredPosition = Vector2.LerpUnclamped(backFrom, backTo, p);
            yield return null;
        }

        dimmingGroup.alpha = 0f;
        panelRoot.SetActive(false);
        dimmingGroup.gameObject.SetActive(false);

        Time.timeScale = previousTimeScale;
        isOpen = false;
        isAnimating = false;
    }

    private IEnumerator SwapRoutine(RectTransform newFront, RectTransform newBack, bool toSettings)
    {
        isAnimating = true;
        PlayPaperSound();

        bool reordered = false;
        float t = 0f;
        while (t < swapDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = ease.Evaluate(Mathf.Clamp01(t / swapDuration));

            // Kertas yang maju: dari slot belakang ke slot depan, terangkat sedikit di tengah jalan
            float lift = Mathf.Sin(p * Mathf.PI) * swapLift;
            newFront.anchoredPosition = Vector2.LerpUnclamped(backSlot.position, frontSlot.position, p) + Vector2.up * lift;
            newFront.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpAngle(backSlot.rotationZ, frontSlot.rotationZ, p));
            newFront.localScale = Vector3.LerpUnclamped(backSlot.scale, frontSlot.scale, p);

            // Kertas yang mundur: dari slot depan ke slot belakang
            newBack.anchoredPosition = Vector2.LerpUnclamped(frontSlot.position, backSlot.position, p);
            newBack.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpAngle(frontSlot.rotationZ, backSlot.rotationZ, p));
            newBack.localScale = Vector3.LerpUnclamped(frontSlot.scale, backSlot.scale, p);

            // Tukar urutan tampilan di tengah animasi supaya tidak ada lompatan visual
            if (!reordered && p >= 0.5f)
            {
                newFront.SetAsLastSibling();
                reordered = true;
            }
            yield return null;
        }

        Place(newFront, frontSlot.position, frontSlot.rotationZ, frontSlot.scale);
        Place(newBack, backSlot.position, backSlot.rotationZ, backSlot.scale);
        newFront.SetAsLastSibling();

        settingsInFront = toSettings;
        isAnimating = false;
    }

    // ---------- Fungsi bantu ----------

    private PageSlot Capture(RectTransform rt)
    {
        return new PageSlot
        {
            position = rt.anchoredPosition,
            rotationZ = rt.localEulerAngles.z,
            scale = rt.localScale
        };
    }

    private void Place(RectTransform rt, Vector2 position, float rotationZ, Vector3 scale)
    {
        rt.anchoredPosition = position;
        rt.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
        rt.localScale = scale;
    }

    private void PlayPaperSound()
    {
        if (paperSource != null && paperClip != null)
            paperSource.PlayOneShot(paperClip);
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}