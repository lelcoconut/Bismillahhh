using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Layar kerja bergaya Slay the Spire:
    // karyawan berjajar di panggung, kartu tugas melengkung di bawah, seret kartu ke karyawan.
    public class GameplayScreen : MonoBehaviour
    {
        [Header("Karyawan hari ini (4 slot)")]
        public DeskView[] meja;

        [Header("Kartu tugas di tangan (5 slot)")]
        public KartuTugasView[] tangan;

        [Header("Panah bidik")]
        public RectTransform akarPanah;
        public RectTransform asalPanah;
        public Image[] titikPanah;
        public Image kepalaPanah;

        [Header("Tumpukan dan penghitung")]
        public RectTransform tumpukanTarik;
        public Button tombolTumpukan;
        public Text jumlahTarik;
        public Text jumlahSelesai;
        public Text jumlahNganggur;

        [Header("Kotak 5 hari")]
        public Image[] kotakHari;
        public Text[] teksHari;
        public Image[] isiBarHari;

        [Header("Jendela daftar tugas")]
        public GameObject panelDaftar;
        public Text daftarTugas;
        public Button latarDaftar;
        public Button tombolTutupDaftar;
        public Button tombolDaftar;

        [Header("Teks dan tombol")]
        public Text info;
        public Text pesan;
        public Button tombolJeda;
        public GameObject ikonJeda;
        public GameObject ikonMain;
        public Button tombolCepat;
        public Text teksCepat;
        public Button tombolMenu;
        public PauseMenu menuJeda;
        public Button tombolMulai;
        public Text teksMulai;

        GameManager game;
        GameSession session;
        TaskCard dragging;
        Vector2 pointer;
        int hoverSeat = -1;
        bool waiting;   // true selama layar hari baru / hasil hari terbuka
        bool paused;
        bool daftarOpen;
        int speed;
        float messageTimer;

        public bool SedangSeret { get { return dragging != null; } }
        public RectTransform AkarPanah { get { return akarPanah; } }
        public Vector2 AsalPanah { get { return asalPanah.anchoredPosition; } }

        public void Init(GameManager manager)
        {
            game = manager;
            for (int i = 0; i < meja.Length; i++) meja[i].Init(this, i);
            foreach (var card in tangan) card.Init(this);
            tombolDaftar.onClick.AddListener(() => BukaDaftar(true));
            tombolTumpukan.onClick.AddListener(() => BukaDaftar(true));
            tombolTutupDaftar.onClick.AddListener(() => BukaDaftar(false));
            latarDaftar.onClick.AddListener(() => BukaDaftar(false));
            tombolJeda.onClick.AddListener(TogglePause);
            tombolCepat.onClick.AddListener(CycleSpeed);
            menuJeda.Init(manager);
            tombolMenu.onClick.AddListener(() => BukaMenuJeda(true));
            tombolMulai.onClick.AddListener(BeginShift);
        }

        public void Open(GameSession newSession)
        {
            if (session != null) session.TaskCompleted -= OnTaskCompleted;
            session = newSession;
            session.TaskCompleted += OnTaskCompleted;

            dragging = null;
            hoverSeat = -1;
            paused = true;
            daftarOpen = false;
            speed = 1;
            teksCepat.text = ">> x1";

            gameObject.SetActive(true);
            panelDaftar.SetActive(false);
            menuJeda.Tutup();
            akarPanah.gameObject.SetActive(false);
            ShowDayStart();
        }

        // ---------- Alur harian ----------
        void SeatWorkers()
        {
            for (int i = 0; i < meja.Length; i++)
            {
                Worker w = i < session.Workers.Count ? session.Workers[i] : null;
                meja[i].SetWorker(w, w == null ? null : game.Foto(w.Data));
            }
        }

        void ShowDayStart()
        {
            waiting = true;
            SeatWorkers();
            RefreshHand();
            Say("", 0f);
            RefreshAll();
            game.layarHariBaru.Show(session.Day, session.Workers, () =>
            {
                waiting = false;
                Say("Seret kartu tugas ke karyawan, lalu tekan MULAI SHIFT.", 9999f);
                RefreshAll();
            });
        }

        void BeginShift()
        {
            if (waiting || daftarOpen || menuJeda.Terbuka || !session.StartShift()) return;
            paused = false;
            bool anyIdle = session.Workers.Exists(w => w.IsIdle) && session.GetHand().Count > 0;
            Say(anyIdle ? "Shift dimulai. Masih ada karyawan menganggur!" : "Shift dimulai.", 2.5f);
        }

        void ShowDayReport()
        {
            waiting = true;
            foreach (var card in tangan) card.CancelDrag();
            BukaDaftar(false);
            menuJeda.Tutup();
            paused = true;
            Say("", 0f);
            RefreshHand();
            RefreshAll();
            game.layarHasilHari.Show(session.LastReport, OnReportContinue);
        }

        void OnReportContinue()
        {
            if (!session.Continue()) return;
            if (session.Phase == DayPhase.Finished) game.FinishGame(session);
            else ShowDayStart();
        }

        // ---------- Aksi pemain ----------
        void TogglePause()
        {
            if (waiting || daftarOpen || menuJeda.Terbuka) return;
            if (session.Phase == DayPhase.Planning)
            {
                BeginShift();
                return;
            }
            paused = !paused;
            Say(paused ? "Jeda. Kamu tetap bisa membagi tugas." : "", paused ? 9999f : 0f);
        }

        void CycleSpeed()
        {
            speed = speed % 3 + 1;
            teksCepat.text = ">> x" + speed;
        }

        void BukaMenuJeda(bool buka)
        {
            if (buka && waiting) return;
            if (!buka) { menuJeda.Tutup(); return; }
            foreach (var card in tangan) card.CancelDrag();
            BukaDaftar(false);
            menuJeda.Buka();
        }

        static bool EscDitekan()
        {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
            var keyboard = UnityEngine.InputSystem.Keyboard.current;
            return keyboard != null && keyboard.escapeKey.wasPressedThisFrame;
#else
            return Input.GetKeyDown(KeyCode.Escape);
#endif
        }

        void BukaDaftar(bool buka)
        {
            if (buka && waiting) return;
            daftarOpen = buka;
            panelDaftar.SetActive(buka);
            if (buka) RefreshDaftar();
        }

        // Dipanggil kartu tugas
        public void SetDragging(TaskCard task) { dragging = task; }
        public void UpdatePanah(Vector2 local) { pointer = local; }
        public void SetHover(int seat, bool on)
        {
            if (on) hoverSeat = seat;
            else if (hoverSeat == seat) hoverSeat = -1;
        }

        public void TryAssign(int seat, TaskCard task)
        {
            if (waiting) return;
            if (!session.Assign(seat, task.Uid))
            {
                Say("Karyawan ini masih sibuk.", 2f);
                return;
            }
            bool match = session.Workers[seat].Data.Matches(task.Template);
            Say(match ? "Cocok! Dikerjakan dengan cepat."
                      : "Kurang cocok: pengerjaannya lambat.", 2.5f);
            RefreshHand();
            RefreshAll();
        }

        public void CancelTask(int seat)
        {
            if (waiting || !session.Cancel(seat)) return;
            Say("Tugas dibatalkan. Progres sejak dibagikan hangus.", 2f);
            RefreshHand();
            RefreshAll();
        }

        void OnTaskCompleted(Worker worker, TaskCard task)
        {
            Say(worker.Data.Name + " menyelesaikan " + task.Template.Title + "!", 2.5f);
        }

        void Say(string text, float duration)
        {
            pesan.text = text;
            messageTimer = duration;
        }

        // ---------- Loop ----------
        void Update()
        {
            if (session == null || session.Phase == DayPhase.Finished) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);

            messageTimer -= dt;
            if (messageTimer <= 0f) pesan.text = "";

            // Tombol Esc: tutup jendela yang terbuka, kalau tidak ada buka menu jeda
            if (EscDitekan() && !waiting)
            {
                if (daftarOpen) BukaDaftar(false);
                else BukaMenuJeda(!menuJeda.Terbuka);
            }

            if (!waiting && !paused && !daftarOpen && !menuJeda.Terbuka)
                session.Tick(dt * speed * GameData.HoursPerDay / Mathf.Max(1f, game.lamaHariDetik));

            RefreshAll();

            if (!waiting && session.Phase == DayPhase.Report) ShowDayReport();
        }

        // Tiap kartu tugas tetap dipegang tampilan yang sama selama masih di tangan,
        // jadi hanya kartu baru yang meluncur keluar dari tumpukan.
        void RefreshHand()
        {
            var cards = session.GetHand();
            var free = new List<KartuTugasView>();
            var assigned = new KartuTugasView[cards.Count];
            foreach (var view in tangan)
            {
                int idx = view.Task == null ? -1 : cards.IndexOf(view.Task);
                if (idx >= 0) assigned[idx] = view;
                else free.Add(view);
            }

            var pile = tumpukanTarik.anchoredPosition;
            for (int i = 0; i < cards.Count; i++)
            {
                if (assigned[i] == null)
                {
                    assigned[i] = free[0];
                    free.RemoveAt(0);
                }
                assigned[i].Bind(cards[i], pile);
                assigned[i].Atur(i, cards.Count);
            }
            foreach (var view in free) view.Bind(null, pile);
            SusunUrutan();
        }

        // Kartu sebelah kanan menimpa sebelah kiri; kartu yang disorot paling depan
        public void SusunUrutan()
        {
            var order = new List<KartuTugasView>(tangan);
            order.Sort((a, b) => a.UrutanGambar.CompareTo(b.UrutanGambar));
            foreach (var view in order) view.transform.SetAsLastSibling();
        }

        void RefreshAll()
        {
            for (int i = 0; i < meja.Length; i++) meja[i].Refresh(dragging, dragging != null && hoverSeat == i);

            bool running = session.Phase == DayPhase.Working && !paused;
            ikonJeda.SetActive(running);
            ikonMain.SetActive(!running);
            bool planning = session.Phase == DayPhase.Planning;
            tombolMulai.interactable = planning && !waiting;
            teksMulai.text = planning ? "MULAI SHIFT" : "BEKERJA...";

            for (int d = 0; d < kotakHari.Length; d++)
            {
                bool done = session.DayFinished[d];
                bool today = d == session.Day;
                teksHari[d].text = "Hari " + (d + 1) +
                                   (done || today ? "\nSelesai " + session.DonePerDay[d] : "");
                kotakHari[d].color = done ? Theme.Good : today ? Theme.Paper : Theme.Light;
                float fill = (session.ElapsedHours - d * GameData.HoursPerDay) / GameData.HoursPerDay;
                isiBarHari[d].rectTransform.anchorMax = new Vector2(Mathf.Clamp01(fill), 1f);
            }

            int grade = GameData.GradeIndex(session.DoneCount);
            string nextGrade = grade + 1 < GameData.Grades.Length
                ? GameData.Grades[grade + 1] + " di " + GameData.MinimumFor(grade + 1) + " tugas"
                : "tertinggi!";
            info.text = "Selesai " + session.DoneCount + " / " + session.Tasks.Count +
                        "     Peringkat " + session.Grade +
                        "\nBerikutnya: " + nextGrade;

            int idle = 0, waitingTasks = 0;
            foreach (var w in session.Workers) if (w.IsIdle) idle++;
            foreach (var t in session.Tasks) if (t.State == TaskState.Waiting) waitingTasks++;
            jumlahNganggur.text = idle.ToString();
            jumlahTarik.text = (waitingTasks - System.Math.Min(GameData.HandSize, waitingTasks)).ToString();
            jumlahSelesai.text = session.DoneCount.ToString();

            RefreshPanah();
            if (daftarOpen) RefreshDaftar();
        }

        // ---------- Panah bidik ----------
        void RefreshPanah()
        {
            bool tampil = dragging != null;
            if (akarPanah.gameObject.activeSelf != tampil) akarPanah.gameObject.SetActive(tampil);
            if (!tampil) return;

            var asal = asalPanah.anchoredPosition;
            float x0 = asal.x, y0 = asal.y, x2 = pointer.x, y2 = pointer.y;
            float x1 = x0 - (x2 - x0) * 0.25f;
            float y1 = y0 + (y2 - y0) * 0.55f + 160f;
            Color warna = WarnaPanah();

            int n = titikPanah.Length;
            for (int i = 0; i < n; i++)
            {
                float t = (i + 1f) / (n + 1f);
                float u = 1f - t;
                var rt = titikPanah[i].rectTransform;
                rt.anchoredPosition = new Vector2(u * u * x0 + 2f * u * t * x1 + t * t * x2,
                                                  u * u * y0 + 2f * u * t * y1 + t * t * y2);
                float s = 0.5f + 0.8f * t;
                rt.localScale = new Vector3(s, s, 1f);
                titikPanah[i].color = warna;
            }

            var head = kepalaPanah.rectTransform;
            head.anchoredPosition = new Vector2(x2, y2);
            float angle = Mathf.Atan2(y2 - y1, x2 - x1) * Mathf.Rad2Deg - 90f;
            head.localEulerAngles = new Vector3(0f, 0f, angle);
            kepalaPanah.color = warna;
        }

        // Putih = belum membidik, hijau = role cocok, kuning = kurang cocok, merah = karyawan sibuk
        Color WarnaPanah()
        {
            if (dragging != null && hoverSeat >= 0 && hoverSeat < session.Workers.Count)
            {
                var w = session.Workers[hoverSeat];
                if (!w.IsIdle) return Theme.Bad;
                return w.Data.Matches(dragging.Template) ? Theme.Good : Theme.Warn;
            }
            return Theme.TextLight;
        }

        // ---------- Jendela daftar tugas ----------
        void RefreshDaftar()
        {
            string text = "";
            foreach (var template in session.Templates)
            {
                int total = 0, done = 0, working = 0;
                foreach (var t in session.Tasks)
                {
                    if (t.Template != template) continue;
                    total++;
                    if (t.State == TaskState.Done) done++;
                    if (t.State == TaskState.Working) working++;
                }
                string color = done == total ? "#7ED67E" : working > 0 ? "#F2C94C" : "#F4EDED";
                text += "<color=" + color + ">" + template.Title + "   " + done + " / " + total + "\n" +
                        "<size=20>   " + RoleInfo.Name(template.Speciality) + " - " + template.Hours + " jam" +
                        (working > 0 ? " - dikerjakan " + working : "") + "</size></color>\n";
            }
            daftarTugas.text = text;
        }
    }
}
