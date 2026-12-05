using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CanvasGroup))]
public class ExitPopup : MonoBehaviour
{
    [Header("Referensi")]
    [Tooltip("Kertas popup (Image popup_paper). Inilah yang jatuh dan bergoyang.")]
    [SerializeField] private RectTransform paper;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    [Header("Animasi buka")]
    [SerializeField] private float openDuration = 0.5f;
    [Tooltip("Dari seberapa jauh di atas kertas jatuh (piksel).")]
    [SerializeField] private float dropDistance = 700f;

    [Header("Animasi tutup")]
    [SerializeField] private float closeDuration = 0.2f;

    [Header("Goyang halus setelah menempel")]
    [SerializeField] private float swayAngle = 0.6f;
    [SerializeField] private float swaySpeed = 1.3f;
    [SerializeField] private float bobAmplitude = 4f;

    [Header("Lainnya")]
    [SerializeField] private bool closeWithEsc = true;

    private enum State { Hidden, Opening, Open, Closing }

    private CanvasGroup group;
    private Vector2 paperBasePos;
    private State state = State.Hidden;
    private float animStart;
    private bool cached;

    private void Awake()
    {
        Cache();
        // kalau popup lupa dinonaktifkan di scene, sembunyikan otomatis
        if (state == State.Hidden) gameObject.SetActive(false);
    }

    private void Cache()
    {
        if (cached) return;
        cached = true;
        group = GetComponent<CanvasGroup>();
        paperBasePos = paper.anchoredPosition;

        if (yesButton != null) yesButton.onClick.AddListener(QuitGame);
        if (noButton != null) noButton.onClick.AddListener(Close);
    }

    // Dipanggil dari tombol EXIT di menu utama (OnClick).
    public void Open()
    {
        Cache();
        if (state == State.Opening || state == State.Open) return;

        state = State.Opening;               // set dulu sebelum diaktifkan (agar Awake tidak menyembunyikannya)
        gameObject.SetActive(true);
        transform.SetAsLastSibling();        // pastikan di atas semua UI lain
        animStart = Time.unscaledTime;
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = true;         // klik tidak tembus ke tombol di belakang

        // TIDAK jadi pilihan default (aman untuk keyboard dan gamepad)
        if (EventSystem.current != null && noButton != null)
            EventSystem.current.SetSelectedGameObject(noButton.gameObject);
    }

    public void Close()
    {
        Cache();
        if (state == State.Hidden || state == State.Closing) return;
        state = State.Closing;
        animStart = Time.unscaledTime;
        group.interactable = false;
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // Application.Quit() tidak jalan di Editor
#else
        Application.Quit();
#endif
    }

    private void Update()
    {
        if (state == State.Hidden) return;

        float now = Time.unscaledTime;

        if (closeWithEsc && state == State.Open && EscPressed())
        {
            Close();
            return;
        }

        switch (state)
        {
            case State.Opening:
            {
                float t = Mathf.Clamp01((now - animStart) / openDuration);
                const float c1 = 1.70158f;
                const float c3 = c1 + 1f;
                float e = 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);   // membal

                group.alpha = Mathf.Clamp01(t * 3f);
                paper.anchoredPosition = paperBasePos + new Vector2(0f, (1f - e) * dropDistance);
                paper.localRotation = Quaternion.identity;

                if (t >= 1f)
                {
                    state = State.Open;
                    group.interactable = true;
                }
                break;
            }

            case State.Open:
            {
                // goyang halus seperti kertas yang baru ditempel
                float angle = Mathf.Sin(now * swaySpeed) * swayAngle;
                float bob = Mathf.Sin(now * 1.7f) * bobAmplitude;
                paper.anchoredPosition = paperBasePos + new Vector2(0f, bob);
                paper.localRotation = Quaternion.Euler(0f, 0f, angle);
                break;
            }

            case State.Closing:
            {
                float t = Mathf.Clamp01((now - animStart) / closeDuration);
                float e = t * t;                                  // makin cepat (ditarik ke atas)
                group.alpha = 1f - t;
                paper.anchoredPosition = paperBasePos + new Vector2(0f, e * 250f);

                if (t >= 1f)
                {
                    state = State.Hidden;
                    paper.anchoredPosition = paperBasePos;
                    paper.localRotation = Quaternion.identity;
                    gameObject.SetActive(false);
                }
                break;
            }
        }
    }

    private bool EscPressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}
