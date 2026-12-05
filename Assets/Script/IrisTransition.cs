using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IrisTransition : MonoBehaviour
{
    public static IrisTransition Instance { get; private set; }

    [Header("Referensi")]
    [SerializeField] private Image irisImage;   // Image fullscreen yang pakai material IrisWipe

    [Header("Pengaturan")]
    [SerializeField] private float duration = 0.6f;
    [SerializeField] private AnimationCurve curve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    [Tooltip("Centang: lingkaran hitam membesar menutup layar. Kosong: layar menyempit jadi lingkaran.")]
    [SerializeField] private bool reversed = true;

    private static readonly int RadiusId = Shader.PropertyToID("_Radius");
    private static readonly int CenterId = Shader.PropertyToID("_Center");
    private static readonly int InvertId = Shader.PropertyToID("_Invert");

    private Material mat;
    private bool busy;

    // radius terbesar yang pasti menutup/membuka seluruh layar, dari titik mana pun
    private float MaxRadius
    {
        get
        {
            float aspect = (float)Screen.width / Screen.height;
            return Mathf.Sqrt(aspect * aspect + 1f) + 0.1f;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // pakai instance material supaya asset aslinya tidak ikut berubah
        mat = new Material(irisImage.material);
        irisImage.material = mat;

        mat.SetVector(CenterId, new Vector4(0.5f, 0.5f, 0, 0));
        mat.SetFloat(InvertId, reversed ? 1f : 0f);
        mat.SetFloat(RadiusId, reversed ? 0f : MaxRadius);   // posisi awal: layar terbuka
        irisImage.raycastTarget = false;
    }

    // Dipanggil dari scene mana pun. Memakai transisi iris kalau tersedia,
    // kalau tidak (misalnya saat mengetes scene gameplay langsung) pindah scene biasa.
    public static void Go(string sceneName, RectTransform focus = null)
    {
        if (Instance != null)
        {
            if (focus != null) Instance.LoadScene(sceneName, focus);
            else Instance.LoadScene(sceneName);
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }

    // Transisi dari tengah layar
    public void LoadScene(string sceneName)
    {
        if (busy) return;
        StartCoroutine(Run(sceneName, new Vector2(0.5f, 0.5f)));
    }

    // Transisi yang menutup ke arah sebuah UI (misal tombol Play)
    public void LoadScene(string sceneName, RectTransform focus)
    {
        if (busy) return;

        Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(null, focus.position);
        Vector2 center = new Vector2(screenPos.x / Screen.width, screenPos.y / Screen.height);
        StartCoroutine(Run(sceneName, center));
    }

    private IEnumerator Run(string sceneName, Vector2 center)
    {
        busy = true;
        irisImage.raycastTarget = true;   // blok klik selama transisi
        mat.SetVector(CenterId, new Vector4(center.x, center.y, 0, 0));

        float open = reversed ? 0f : MaxRadius;     // radius saat layar terbuka
        float closed = reversed ? MaxRadius : 0f;   // radius saat layar tertutup

        // 1. Tutup
        yield return Animate(open, closed);

        // 2. Load scene
        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;
        yield return null;
        Time.timeScale = 1f;   // jaga-jaga kalau game sedang di-pause atau dipercepat

        // 3. Buka lagi
        if (!reversed) mat.SetVector(CenterId, new Vector4(0.5f, 0.5f, 0, 0));
        yield return Animate(closed, open);

        irisImage.raycastTarget = false;
        busy = false;
    }

    private IEnumerator Animate(float from, float to)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float k = curve.Evaluate(Mathf.Clamp01(t / duration));
            mat.SetFloat(RadiusId, Mathf.Lerp(from, to, k));
            yield return null;
        }
        mat.SetFloat(RadiusId, to);
    }
}
