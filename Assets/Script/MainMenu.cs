using UnityEngine;
using UnityEngine.SceneManagement;   // BARU: baris 2, wajib untuk pindah scene
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject creditPanel;
    public GameObject exitPanel;
    public GameObject penghalang;

    public string namaSceneGame = "Game";   // BARU: isi sesuai nama scene game kamu

    public float durasi = 0.3f;

    // Arah gerak panel Settings dan Credit.
    // Vector2.up = dari/ke atas, Vector2.down = dari/ke bawah, Vector2.right = kanan, Vector2.left = kiri.
    // NonSerialized: nilainya hanya diatur dari sini, tidak tertimpa nilai lama yang tersimpan di scene.
    [System.NonSerialized] public Vector2 arahMasuk = Vector2.up;     // panel muncul dari atas
    [System.NonSerialized] public Vector2 arahKeluar = Vector2.down;  // panel hilang ke bawah

    Vector2 posisiSettings;
    Vector2 posisiCredit;
    Vector2 posisiExit;

    bool sedangGeser = false;
    bool popupTerbuka = false;

    void Start()
    {
        posisiSettings = settingsPanel.GetComponent<RectTransform>().anchoredPosition;
        posisiCredit = creditPanel.GetComponent<RectTransform>().anchoredPosition;
        posisiExit = exitPanel.GetComponent<RectTransform>().anchoredPosition;

        settingsPanel.SetActive(false);
        creditPanel.SetActive(false);
        exitPanel.SetActive(false);
        penghalang.SetActive(false);
    }

    // ----- Play -----
    // BARU: seluruh fungsi ini
    public void MulaiGame()
    {
        if (popupTerbuka) return;
        Transisi.Pindah(namaSceneGame);
    }

    // ----- Settings (masuk dari atas, keluar ke bawah) -----
    public void BukaSettings()
    {
        if (sedangGeser || popupTerbuka) return;
        popupTerbuka = true;
        penghalang.SetActive(true);
        StartCoroutine(Geser(settingsPanel, posisiSettings, true, arahMasuk));
    }

    public void TutupSettings()
    {
        if (sedangGeser) return;
        StartCoroutine(Geser(settingsPanel, posisiSettings, false, arahKeluar));
    }

    // ----- Credit (masuk dari atas, keluar ke bawah) -----
    public void BukaCredit()
    {
        if (sedangGeser || popupTerbuka) return;
        popupTerbuka = true;
        penghalang.SetActive(true);
        StartCoroutine(Geser(creditPanel, posisiCredit, true, arahMasuk));
    }

    public void TutupCredit()
    {
        if (sedangGeser) return;
        StartCoroutine(Geser(creditPanel, posisiCredit, false, arahKeluar));
    }

    // ----- Exit (masuk dari bawah) -----
    public void BukaExit()
    {
        if (sedangGeser || popupTerbuka) return;
        popupTerbuka = true;
        penghalang.SetActive(true);
        StartCoroutine(Geser(exitPanel, posisiExit, true, Vector2.down));
    }

    public void TutupExit()
    {
        if (sedangGeser) return;
        StartCoroutine(Geser(exitPanel, posisiExit, false, Vector2.down));
    }

    public void KeluarGame()
    {
        Debug.Log("Keluar dari game");
        Application.Quit();
    }

    IEnumerator Geser(GameObject panel, Vector2 posisiAsli, bool masuk, Vector2 arah)
    {
        sedangGeser = true;

        RectTransform rt = panel.GetComponent<RectTransform>();
        RectTransform induk = (RectTransform)rt.parent;

        Vector2 jarak = new Vector2(arah.x * induk.rect.width, arah.y * induk.rect.height);
        Vector2 posisiLuar = posisiAsli + jarak;

        Vector2 awal;
        Vector2 akhir;
        if (masuk)
        {
            awal = posisiLuar;
            akhir = posisiAsli;
            rt.anchoredPosition = awal;
            panel.SetActive(true);
        }
        else
        {
            awal = posisiAsli;
            akhir = posisiLuar;
        }

        float waktu = 0f;
        while (waktu < durasi)
        {
            waktu += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, waktu / durasi);
            rt.anchoredPosition = Vector2.Lerp(awal, akhir, t);
            yield return null;
        }

        rt.anchoredPosition = akhir;

        if (!masuk)
        {
            panel.SetActive(false);
            rt.anchoredPosition = posisiAsli;
            penghalang.SetActive(false);
            popupTerbuka = false;
        }

        sedangGeser = false;
    }
}
