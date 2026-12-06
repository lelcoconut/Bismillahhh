using System.Collections;
using UnityEngine;

/// <summary>
/// Tampilan kertas untuk menu jeda. Dipasang di objek Jendela_Jeda (yang memiliki komponen PauseMenu).
///
/// Cara kerja:
/// - Saat Jendela_Jeda aktif (PauseMenu.Buka), objek tampilan kertas dinyalakan dan animasi naik diputar.
/// - Saat Jendela_Jeda nonaktif (PauseMenu.Tutup), objek tampilan kertas dimatikan dan posisinya direset.
/// - Status jeda (Terbuka), Esc, tombol MENU, dan penghentian jam game tetap diurus kode tim.
///   Skrip ini TIDAK memakai Time.timeScale dan TIDAK membaca tombol Esc.
///
/// Semua animasi memakai unscaledDeltaTime.
/// </summary>
public class PaperPauseController : MonoBehaviour
{
    [Header("Referensi UI")]
    [Tooltip("Objek yang dinyalakan selama menu terbuka (misalnya PauseBackground dan PanelPause)")]
    [SerializeField] private GameObject[] showWhileOpen;
    [Tooltip("Canvas Group untuk efek fade latar gelap (boleh kosong)")]
    [SerializeField] private CanvasGroup dimmingGroup;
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

    private struct PageSlot
    {
        public Vector2 position;
        public float rotationZ;
        public Vector3 scale;
    }

    private PageSlot frontSlot;
    private PageSlot backSlot;

    private bool isAnimating;
    private bool settingsInFront;
    private bool closing;

    private void Awake()
    {
        if (pageMain == null || pageSettings == null)
        {
            Debug.LogError("PaperPauseController: Page Main dan Page Settings belum diisi.", this);
            enabled = false;
            return;
        }

        // Posisi awal kedua kertas di scene dipakai sebagai slot depan dan belakang
        frontSlot = Capture(pageMain);
        backSlot = Capture(pageSettings);
    }

    // Dipanggil otomatis saat Jendela_Jeda menjadi aktif (PauseMenu.Buka)
    private void OnEnable()
    {
        isAnimating = false;
        closing = false;
        settingsInFront = false;

        SetShown(true);
        pageMain.gameObject.SetActive(true);
        pageSettings.gameObject.SetActive(true);
        SetDimAlpha(0f);

        // Kertas utama di depan, kertas Setting di belakang
        pageSettings.SetAsFirstSibling();
        pageMain.SetAsLastSibling();

        PlayPaperSound();
        StartCoroutine(OpenRoutine());
    }

    // Dipanggil otomatis saat Jendela_Jeda menjadi nonaktif (PauseMenu.Tutup)
    private void OnDisable()
    {
        StopAllCoroutines();
        isAnimating = false;
        closing = false;

        // Kembalikan kertas ke slot supaya pembukaan berikutnya selalu mulai dari kondisi bersih
        if (pageMain != null) Place(pageMain, frontSlot.position, frontSlot.rotationZ, frontSlot.scale);
        if (pageSettings != null) Place(pageSettings, backSlot.position, backSlot.rotationZ, backSlot.scale);

        SetDimAlpha(0f);
        SetShown(false);
    }

    // ---------- Fungsi publik ----------

    /// <summary>Sambungkan ke PauseMenu.saatPengaturanDiklik.</summary>
    public void ShowSettings()
    {
        if (isAnimating || closing || settingsInFront) return;
        StartCoroutine(SwapRoutine(pageSettings, pageMain, true));
    }

    /// <summary>Sambungkan ke tombol Back di kertas Setting.</summary>
    public void ShowMain()
    {
        if (isAnimating || closing || !settingsInFront) return;
        StartCoroutine(SwapRoutine(pageMain, pageSettings, false));
    }

    /// <summary>
    /// Opsional: menutup dengan animasi kertas turun, lalu menonaktifkan Jendela_Jeda.
    /// Hanya dipakai kalau PauseMenu.Tutup() diubah untuk memanggilnya.
    /// </summary>
    public void CloseWithAnimation()
    {
        if (!isActiveAndEnabled || closing) return;
        StopAllCoroutines();
        isAnimating = false;
        StartCoroutine(CloseRoutine());
    }

    // ---------- Animasi ----------

    private IEnumerator OpenRoutine()
    {
        isAnimating = true;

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

            SetDimAlpha(mainT);
            pageMain.anchoredPosition = Vector2.LerpUnclamped(mainStart, frontSlot.position, mainT);
            pageSettings.anchoredPosition = Vector2.LerpUnclamped(backStart, backSlot.position, backT);
            yield return null;
        }

        SetDimAlpha(1f);
        Place(pageMain, frontSlot.position, frontSlot.rotationZ, frontSlot.scale);
        Place(pageSettings, backSlot.position, backSlot.rotationZ, backSlot.scale);
        isAnimating = false;
    }

    private IEnumerator CloseRoutine()
    {
        closing = true;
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

            SetDimAlpha(1f - p);
            pageMain.anchoredPosition = Vector2.LerpUnclamped(mainFrom, mainTo, p);
            pageSettings.anchoredPosition = Vector2.LerpUnclamped(backFrom, backTo, p);
            yield return null;
        }

        // Menonaktifkan objek ini memicu OnDisable, yang merapikan semuanya
        gameObject.SetActive(false);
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

    private void SetShown(bool shown)
    {
        if (showWhileOpen == null) return;
        foreach (GameObject go in showWhileOpen)
        {
            if (go != null) go.SetActive(shown);
        }
    }

    private void SetDimAlpha(float alpha)
    {
        if (dimmingGroup != null) dimmingGroup.alpha = alpha;
    }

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
}