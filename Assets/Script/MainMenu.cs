using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public GameObject settingsPanel;
    public GameObject creditPanel;

    // Slot untuk tombol menu (drag dari Hierarchy)
    public Button settingsButton;
    public Button creditButton;
    public Button exitButton;

    void Start()
    {
        settingsPanel.SetActive(false);
        creditPanel.SetActive(false);
    }

    public void BukaSettings()
    {
        settingsPanel.SetActive(true);
        AktifkanTombolMenu(false);   // tombol menu dimatikan
    }

    public void TutupSettings()
    {
        settingsPanel.SetActive(false);
        AktifkanTombolMenu(true);    // tombol menu dinyalakan lagi
    }

    public void BukaCredit()
    {
        creditPanel.SetActive(true);
        AktifkanTombolMenu(false);
    }

    public void TutupCredit()
    {
        creditPanel.SetActive(false);
        AktifkanTombolMenu(true);
    }

    public void KeluarGame()
    {
        Debug.Log("Keluar dari game");
        Application.Quit();
    }

    // Fungsi bantu: menyalakan atau mematikan semua tombol menu
    void AktifkanTombolMenu(bool aktif)
    {
        settingsButton.interactable = aktif;
        creditButton.interactable = aktif;
        exitButton.interactable = aktif;
    }
}