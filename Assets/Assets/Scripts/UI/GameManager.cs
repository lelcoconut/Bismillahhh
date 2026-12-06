using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

namespace MangaStudio.UI
{
    // Pengatur alur: pilih kartu -> kerja 5 hari -> peringkat -> main lagi
    public class GameManager : MonoBehaviour
    {
        [Header("Isi game")]
        public List<DataKaryawan> karyawan = new List<DataKaryawan>();
        public List<DataTugas> tugas = new List<DataTugas>();
        [Tooltip("Lama 1 hari dalam detik pada kecepatan x1")]
        public float lamaHariDetik = 30f;
        [Tooltip("Nama scene main menu buatan tim. Boleh kosong")]
        public string namaSceneMenu = "";

        [Header("Layar (sudah terisi otomatis)")]
        public DeckScreen layarPilih;
        public GameplayScreen layarKerja;
        public DayStartOverlay layarHariBaru;
        public DayReportOverlay layarHasilHari;
        public ResultScreen layarPeringkat;

        public DeckSelection Selection { get; private set; }

        readonly System.Random random = new System.Random();
        readonly List<TaskTemplate> templates = new List<TaskTemplate>();

        void Start()
        {
            SiapkanInput();

            if (karyawan.Count < GameData.DeckSize || tugas.Count == 0)
            {
                Debug.LogError("GameManager: butuh minimal " + GameData.DeckSize + " karyawan dan 1 jenis tugas.");
                return;
            }

            var pool = new List<Employee>();
            for (int i = 0; i < karyawan.Count; i++)
                pool.Add(new Employee(i, karyawan[i].nama, karyawan[i].speciality));
            foreach (var t in tugas)
                templates.Add(new TaskTemplate(t.judul, t.speciality, Mathf.Max(0.5f, t.jamKerja)));
            Selection = new DeckSelection(pool);

            layarPilih.Init(this);
            layarKerja.Init(this);
            layarHariBaru.Init(this);
            layarHasilHari.Init();
            layarPeringkat.Init(this);
            ShowDeck();
        }

        // Proyek yang memakai Input System baru butuh daftar aksi di EventSystem
        static void SiapkanInput()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            if (EventSystem.current == null) return;
            var module = EventSystem.current.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (module != null && module.actionsAsset == null) module.AssignDefaultActions();
#endif
        }

        public Sprite Foto(Employee e) { return karyawan[e.Id].foto; }

        void HideAll()
        {
            layarPilih.gameObject.SetActive(false);
            layarKerja.gameObject.SetActive(false);
            layarHariBaru.gameObject.SetActive(false);
            layarHasilHari.gameObject.SetActive(false);
            layarPeringkat.gameObject.SetActive(false);
        }

        public void ShowDeck()
        {
            HideAll();
            layarPilih.Open();
        }

        public void StartGame()
        {
            if (!Selection.IsReady) return;
            HideAll();
            layarKerja.Open(new GameSession(Selection.Deck, templates, random));
        }

        public void FinishGame(GameSession session)
        {
            HideAll();
            layarPeringkat.Open(session);
        }

        public bool HasMenuScene
        {
            get { return !string.IsNullOrEmpty(namaSceneMenu) && Application.CanStreamedLevelBeLoaded(namaSceneMenu); }
        }

        // Ke main menu tim kalau ada, kalau tidak kembali ke pilih kartu
        public void BackToMenu()
        {
            if (HasMenuScene) SceneManager.LoadScene(namaSceneMenu);
            else ShowDeck();
        }
    }
}
