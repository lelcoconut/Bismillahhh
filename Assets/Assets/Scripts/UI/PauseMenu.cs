using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Menu jeda: Lanjut, Pengaturan, dan kembali ke menu utama.
    // Waktu game berhenti selama menu ini terbuka.
    public class PauseMenu : MonoBehaviour
    {
        public Button tombolLanjut;
        public Button tombolPengaturan;
        public Button tombolKeMenu;
        public Text teksKeMenu;
        public Text catatan;

        [Tooltip("Sambungkan ke panel Pengaturan buatan temanmu (tombol + di bawah, seret objeknya, pilih fungsi)")]
        public UnityEvent saatPengaturanDiklik = new UnityEvent();

        GameManager game;
        float konfirmasi;

        public bool Terbuka { get { return gameObject.activeSelf; } }

        public void Init(GameManager manager)
        {
            game = manager;
            tombolLanjut.onClick.AddListener(Tutup);
            tombolPengaturan.onClick.AddListener(OnPengaturan);
            tombolKeMenu.onClick.AddListener(OnKeMenu);
        }

        public void Buka()
        {
            gameObject.SetActive(true);
            konfirmasi = 0f;
            catatan.text = "";
            teksKeMenu.text = Label();
        }

        public void Tutup() { gameObject.SetActive(false); }

        string Label()
        {
            return game.HasMenuScene ? "KE MENU UTAMA" : "ULANG DARI PILIH KARYAWAN";
        }

        void OnPengaturan()
        {
            if (saatPengaturanDiklik.GetPersistentEventCount() == 0)
            {
                catatan.text = "Pengaturan belum disambungkan.\nSambungkan lewat Inspector objek Jendela_Jeda.";
                return;
            }
            saatPengaturanDiklik.Invoke();
        }

        // Klik dua kali supaya progres tidak hilang karena salah klik
        void OnKeMenu()
        {
            if (konfirmasi > 0f)
            {
                game.BackToMenu();
                return;
            }
            konfirmasi = 3f;
            teksKeMenu.text = "YAKIN? PROGRES HILANG";
        }

        void Update()
        {
            if (konfirmasi <= 0f) return;
            konfirmasi -= Time.unscaledDeltaTime;
            if (konfirmasi <= 0f) teksKeMenu.text = Label();
        }
    }
}
