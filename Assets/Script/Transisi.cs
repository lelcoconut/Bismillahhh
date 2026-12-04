using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class Transisi : MonoBehaviour
{
    public static Transisi instance;

    public CanvasGroup canvasGroup;   // drag TransisiCanvas ke sini
    public float durasi = 0.5f;       // lama fade (detik)

    bool sedangPindah = false;

    void Awake()
    {
        // Kalau sudah ada Transisi lain (dari scene sebelumnya), hancurkan yang baru
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);   // tetap hidup saat pindah scene

        canvasGroup.alpha = 0f;
        canvasGroup.blocksRaycasts = false;
    }

    // Cara memanggil dari script lain: Transisi.Pindah("NamaScene");
    public static void Pindah(string namaScene)
    {
        if (instance == null)
        {
            SceneManager.LoadScene(namaScene);   // cadangan kalau Transisi tidak ada
            return;
        }
        instance.MulaiPindah(namaScene);
    }

    void MulaiPindah(string namaScene)
    {
        if (sedangPindah) return;
        StartCoroutine(ProsesPindah(namaScene));
    }

    IEnumerator ProsesPindah(string namaScene)
    {
        sedangPindah = true;
        canvasGroup.blocksRaycasts = true;   // klik diblokir selama transisi

        // Musik langsung mulai berganti bersamaan dengan layar menggelap
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PilihMusik(namaScene);
        }

        // 1. Layar jadi hitam
        yield return Fade(0f, 1f);

        // 2. Muat scene baru
        AsyncOperation muat = SceneManager.LoadSceneAsync(namaScene);
        while (!muat.isDone)
        {
            yield return null;
        }

        // 3. Layar terang kembali
        yield return Fade(1f, 0f);

        canvasGroup.blocksRaycasts = false;
        sedangPindah = false;
    }

    IEnumerator Fade(float dari, float ke)
    {
        float t = 0f;
        while (t != 1f)
        {
            t = Mathf.MoveTowards(t, 1f, Time.unscaledDeltaTime / durasi);
            canvasGroup.alpha = Mathf.Lerp(dari, ke, t);
            yield return null;
        }
    }
}