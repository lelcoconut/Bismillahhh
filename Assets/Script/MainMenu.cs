using UnityEngine;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject creditPanel;
    public GameObject penghalang;   // BARU: penghalang klik

    public float durasi = 0.3f;

    Vector2 posisiSettings;
    Vector2 posisiCredit;

    bool sedangGeser = false;
    bool popupTerbuka = false;      // BARU: true kalau ada pop up yang sedang terbuka

    void Start()
    {
        posisiSettings = settingsPanel.GetComponent<RectTransform>().anchoredPosition;
        posisiCredit = creditPanel.GetComponent<RectTransform>().anchoredPosition;

        settingsPanel.SetActive(false);
        creditPanel.SetActive(false);
        penghalang.SetActive(false);
    }

    public void BukaSettings()
    {
        // Tolak kalau sedang geser ATAU sudah ada pop up terbuka
        if (sedangGeser || popupTerbuka) return;
        popupTerbuka = true;
        penghalang.SetActive(true);
        StartCoroutine(Geser(settingsPanel, posisiSettings, true));
    }

    public void TutupSettings()
    {
        if (sedangGeser) return;
        StartCoroutine(Geser(settingsPanel, posisiSettings, false));
    }

    public void BukaCredit()
    {
        if (sedangGeser || popupTerbuka) return;
        popupTerbuka = true;
        penghalang.SetActive(true);
        StartCoroutine(Geser(creditPanel, posisiCredit, true));
    }

    public void TutupCredit()
    {
        if (sedangGeser) return;
        StartCoroutine(Geser(creditPanel, posisiCredit, false));
    }

    public void KeluarGame()
    {
        // Exit tidak boleh jalan saat pop up terbuka
        if (popupTerbuka) return;
        Debug.Log("Keluar dari game");
        Application.Quit();
    }

    IEnumerator Geser(GameObject panel, Vector2 posisiAsli, bool masuk)
    {
        sedangGeser = true;

        RectTransform rt = panel.GetComponent<RectTransform>();
        float lebar = ((RectTransform)rt.parent).rect.width;
        Vector2 posisiKanan = posisiAsli + new Vector2(lebar, 0);

        Vector2 awal;
        Vector2 akhir;
        if (masuk)
        {
            awal = posisiKanan;
            akhir = posisiAsli;
            rt.anchoredPosition = awal;
            panel.SetActive(true);
        }
        else
        {
            awal = posisiAsli;
            akhir = posisiKanan;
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
            penghalang.SetActive(false);   // BARU: penghalang dimatikan
            popupTerbuka = false;          // BARU: menu bisa dipakai lagi
        }

        sedangGeser = false;
    }
}