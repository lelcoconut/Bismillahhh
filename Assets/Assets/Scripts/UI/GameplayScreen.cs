using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Layar kerja: 5 hari di atas, daftar tugas di kiri, meja di tengah, kartu di bawah
    public class GameplayScreen : MonoBehaviour
    {
        [Header("Meja (4 pertama diisi karyawan)")]
        public DeskView[] meja;

        [Header("Kartu tugas")]
        public KartuTugasView[] tangan;
        public KartuTugasView bayangan;

        [Header("Kotak 5 hari")]
        public Image[] kotakHari;
        public Text[] teksHari;
        public Image[] isiBarHari;

        [Header("Panel")]
        public EmployeePanel panel;
        public RectTransform laci;
        public Text daftarTugas;
        public Button tombolLaci;
        public Text teksTombolLaci;

        [Header("Teks dan tombol")]
        public Text info;
        public Text pesan;
        public Button tombolJeda;
        public GameObject ikonJeda;
        public GameObject ikonMain;
        public Button tombolCepat;
        public Text teksCepat;
        public Button tombolMenu;
        public Text teksMenu;
        public Button tombolMulai;

        GameManager game;
        GameSession session;
        TaskCard dragging;
        bool waiting;   // true selama layar hari baru / hasil hari terbuka
        bool paused;
        bool drawerOpen;
        int speed;
        float messageTimer, menuTimer, drawerOpenX;

        public void Init(GameManager manager)
        {
            game = manager;
            for (int i = 0; i < meja.Length; i++) meja[i].Init(this, i);
            foreach (var card in tangan) card.Init(this, bayangan);
            panel.Init(this);
            drawerOpenX = laci.anchoredPosition.x;
            tombolLaci.onClick.AddListener(() => drawerOpen = !drawerOpen);
            tombolJeda.onClick.AddListener(TogglePause);
            tombolCepat.onClick.AddListener(CycleSpeed);
            tombolMenu.onClick.AddListener(OnMenuClicked);
            tombolMulai.onClick.AddListener(BeginShift);
        }

        public void Open(GameSession newSession)
        {
            if (session != null) session.TaskCompleted -= OnTaskCompleted;
            session = newSession;
            session.TaskCompleted += OnTaskCompleted;

            dragging = null;
            paused = true;
            drawerOpen = true;
            speed = 1;
            menuTimer = 0f;
            teksCepat.text = ">> x1";

            gameObject.SetActive(true);
            bayangan.gameObject.SetActive(false);
            panel.Close();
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
            if (waiting || !session.StartShift()) return;
            paused = false;
            bool anyIdle = session.Workers.Exists(w => w.IsIdle) && session.GetHand().Count > 0;
            Say(anyIdle ? "Shift dimulai. Masih ada karyawan menganggur!" : "Shift dimulai.", 2.5f);
        }

        void ShowDayReport()
        {
            waiting = true;
            foreach (var card in tangan) card.CancelDrag();
            panel.Close();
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

        // Klik dua kali supaya progres tidak hilang karena salah klik
        void OnMenuClicked()
        {
            if (menuTimer > 0f)
            {
                game.BackToMenu();
                return;
            }
            menuTimer = 3f;
            paused = true;
            Say("Klik sekali lagi untuk keluar. Progres akan hilang.", 3f);
        }

        public void SetDragging(TaskCard task) { dragging = task; }

        public void TryAssign(int seat, TaskCard task)
        {
            if (waiting) return;
            if (!session.Assign(seat, task.Uid))
            {
                Say("Karyawan ini masih sibuk.", 2f);
                return;
            }
            bool match = session.Workers[seat].Data.Role == task.Template.Role;
            Say(match ? "Cocok! Dikerjakan dengan cepat."
                      : "Kurang cocok: pengerjaannya lambat.", 2.5f);
            RefreshHand();
            RefreshAll();
        }

        public void CancelTask(int seat)
        {
            if (!session.Cancel(seat)) return;
            Say("Tugas dibatalkan. Progres sejak dibagikan hangus.", 2f);
            RefreshHand();
            RefreshAll();
        }

        public void SelectWorker(int seat)
        {
            if (seat < 0 || panel.SelectedIndex == seat) panel.Close();
            else panel.Open(session.Workers[seat], seat, game.Foto(session.Workers[seat].Data));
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

            menuTimer -= dt;
            messageTimer -= dt;
            if (messageTimer <= 0f) pesan.text = "";

            if (!waiting && !paused)
                session.Tick(dt * speed * GameData.HoursPerDay / Mathf.Max(1f, game.lamaHariDetik));

            RefreshAll();

            if (!waiting && session.Phase == DayPhase.Report) ShowDayReport();
        }

        void RefreshHand()
        {
            var cards = session.GetHand();
            for (int i = 0; i < tangan.Length; i++)
                tangan[i].Bind(i < cards.Count ? cards[i] : null);
        }

        void RefreshAll()
        {
            for (int i = 0; i < meja.Length; i++) meja[i].Refresh(dragging, panel.SelectedIndex == i);
            panel.Refresh();

            bool running = session.Phase == DayPhase.Working && !paused;
            ikonJeda.SetActive(running);
            ikonMain.SetActive(!running);
            tombolMulai.gameObject.SetActive(session.Phase == DayPhase.Planning && !waiting);
            teksMenu.text = menuTimer > 0f ? "YAKIN?" : "MENU";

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
            info.text = "Selesai: " + session.DoneCount + " / " + session.Tasks.Count +
                        "\nPeringkat: " + session.Grade +
                        "\nBerikutnya: " + nextGrade;

            RefreshDrawer();
        }

        void RefreshDrawer()
        {
            var pos = laci.anchoredPosition;
            float target = drawerOpen ? drawerOpenX : drawerOpenX - laci.sizeDelta.x;
            pos.x = Mathf.Lerp(pos.x, target, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
            laci.anchoredPosition = pos;
            teksTombolLaci.text = drawerOpen ? "<" : ">";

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
                text += "<color=" + color + ">" + template.Title + "  " + done + "/" + total + "\n" +
                        "<size=18>   " + template.Role + (working > 0 ? " - dikerjakan " + working : "") +
                        "</size></color>\n";
            }
            daftarTugas.text = text;
        }
    }
}
