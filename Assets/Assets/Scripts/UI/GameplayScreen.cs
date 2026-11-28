using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Layar utama: 5 hari di atas, daftar tugas di kiri, meja di tengah, kartu di bawah.
    public class GameplayScreen : ScreenBase
    {
        static readonly Vector2[] DeskPositions =
        {
            new Vector2(-230, 190), new Vector2(90, 190), new Vector2(410, 190),
            new Vector2(-230, -140), new Vector2(90, -140), new Vector2(410, -140)
        };
        // Urutan meja yang ditempati 4 karyawan; sisanya kosong
        static readonly int[] SeatOrder = { 1, 2, 3, 4, 0, 5 };

        WeekSession session;
        readonly List<DeskView> desks = new List<DeskView>();
        readonly List<TaskCardView> hand = new List<TaskCardView>();
        readonly RectTransform[] dayFills = new RectTransform[GameData.Days];
        readonly Image[] dayBoxes = new Image[GameData.Days];
        readonly Text[] dayTexts = new Text[GameData.Days];
        EmployeePanel panel;
        RectTransform drawer;
        Text drawerText, drawerTab, info, message, speedText, menuText;
        float menuConfirmTimer;
        GameObject pauseIcon, playIcon;
        TaskCard dragging;

        bool paused = true;
        bool drawerOpen = true;
        int speed = 1;
        float messageTimer;
        float endTimer = 1.5f;
        bool finished;

        public void Build(WeekSession weekSession)
        {
            session = weekSession;
            session.TaskCompleted += OnTaskCompleted;

            BuildDesks();
            BuildTopBar();
            BuildDrawer();
            BuildHand();
            panel = EmployeePanel.Create(this, Root);

            message = UIFactory.Label(Root, "", 30, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(message, 0, 360, 1200, 44);
            Say("Seret kartu tugas ke karyawan, lalu tekan tombol main.", 9999f);

            RefreshHand();
            RefreshAll();
        }

        // ---------- Membangun UI ----------
        void BuildTopBar()
        {
            var pause = UIFactory.Button(Root, "", 30, Theme.Dark, Color.white, TogglePause);
            UIFactory.Place(pause, -520, 450, 90, 76);
            pauseIcon = UIFactory.Empty(pause.transform, "PauseIcon").gameObject;
            UIFactory.Stretch((RectTransform)pauseIcon.transform);
            for (int i = -1; i <= 1; i += 2)
            {
                var stick = UIFactory.Panel(pauseIcon.transform, "Stick", Color.white);
                UIFactory.Place(stick, i * 13, 0, 14, 42);
            }
            var play = UIFactory.Label(pause.transform, ">", 52, Color.white, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(play.rectTransform);
            playIcon = play.gameObject;

            for (int d = 0; d < GameData.Days; d++)
            {
                float x = (d - 2) * 175f;
                var box = UIFactory.Panel(Root, "Day", Theme.Light, true);
                UIFactory.Place(box, x, 462, 160, 66);
                dayBoxes[d] = box.GetComponent<Image>();
                dayTexts[d] = UIFactory.Label(box, "", 20, Theme.Ink, TextAnchor.MiddleCenter, true);
                UIFactory.Stretch(dayTexts[d].rectTransform);
                dayFills[d] = UIFactory.Bar(Root, x, 415, 170, 14, Theme.Warn);
            }

            var fast = UIFactory.Button(Root, "", 32, Theme.Dark, Color.white, CycleSpeed);
            UIFactory.Place(fast, 530, 450, 120, 76);
            speedText = fast.GetComponentInChildren<Text>();
            speedText.text = ">> x1";

            info = UIFactory.Label(Root, "", 26, Theme.TextLight, TextAnchor.UpperLeft, true);
            UIFactory.Place(info, 24, -20, 330, 110, 0f, 1f);

            var menu = UIFactory.Button(Root, "MENU", 24, Theme.Dark, Color.white, OnMenuClicked);
            UIFactory.Place(menu, -24, -24, 130, 56, 1f, 1f);
            menuText = menu.GetComponentInChildren<Text>();
        }

        void BuildDesks()
        {
            // Meja bos di kiri (hiasan)
            var boss = UIFactory.Picture(Root, "BossDesk", Art.Desk);
            UIFactory.Place(boss, -480, 20, 192, 128);
            boss.rectTransform.localEulerAngles = new Vector3(0, 0, 90);

            for (int seat = 0; seat < SeatOrder.Length; seat++)
            {
                Worker w = seat < session.Workers.Count ? session.Workers[seat] : null;
                desks.Add(DeskView.Create(this, Root, DeskPositions[SeatOrder[seat]], w, seat));
            }
        }

        void BuildDrawer()
        {
            drawer = UIFactory.Panel(Root, "Drawer", Theme.Dark, true);
            UIFactory.Place(drawer, 0, 0, 370, 640, 0f, 0.5f);
            drawer.GetComponent<Image>().raycastTarget = true;

            var title = UIFactory.Label(drawer, "TUGAS MINGGU INI", 28, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(title, 0, 275, 340, 40);

            drawerText = UIFactory.Label(drawer, "", 23, Theme.TextLight, TextAnchor.UpperLeft);
            drawerText.supportRichText = true;
            UIFactory.Place(drawerText, 0, -35, 320, 540);

            var tab = UIFactory.Button(drawer, "<", 36, Theme.Dark, Color.white, () => drawerOpen = !drawerOpen);
            UIFactory.Place(tab, 50, 0, 62, 170, 1f, 0.5f);
            drawerTab = tab.GetComponentInChildren<Text>();
        }

        void BuildHand()
        {
            // Wadah sendiri supaya urutan tumpukan kartu tidak mengganggu UI lain
            var container = UIFactory.Empty(Root, "Hand");
            UIFactory.Stretch(container);
            for (int i = 0; i < GameData.HandSize; i++)
                hand.Add(TaskCardView.Create(this, container, (i - 2) * 230f));
        }

        // ---------- Aksi pemain ----------
        void TogglePause()
        {
            paused = !paused;
            Say(paused ? "Jeda. Kamu tetap bisa membagi tugas." : "", paused ? 9999f : 0f);
        }

        void CycleSpeed()
        {
            speed = speed % 3 + 1;
            speedText.text = ">> x" + speed;
        }

        // Klik dua kali supaya progres tidak hilang karena salah klik
        void OnMenuClicked()
        {
            if (menuConfirmTimer > 0f)
            {
                App.ShowMainMenu();
                return;
            }
            menuConfirmTimer = 3f;
            paused = true;
            Say("Klik sekali lagi untuk keluar. Progres akan hilang.", 3f);
        }

        public void SetDragging(TaskCard task)
        {
            dragging = task;
        }

        public void TryAssign(int workerIndex, TaskCard task)
        {
            if (!session.Assign(workerIndex, task.Uid))
            {
                Say("Karyawan ini masih sibuk.", 2f);
                return;
            }
            Say(task.Matched ? "Cocok! Dikerjakan dengan cepat."
                             : "Kurang cocok: lambat dan bayaran setengah.", 2.5f);
            RefreshHand();
            RefreshAll();
        }

        public void CancelTask(int workerIndex)
        {
            if (!session.Cancel(workerIndex)) return;
            Say("Tugas dibatalkan, progres hangus.", 2f);
            RefreshHand();
            RefreshAll();
        }

        public void SelectWorker(int index)
        {
            if (index < 0 || panel.SelectedIndex == index) panel.Close();
            else panel.Open(session.Workers[index], index);
        }

        void OnTaskCompleted(Worker worker, TaskCard task)
        {
            Say(worker.Data.Name + " menyelesaikan " + task.Template.Title + "!", 2.5f);
        }

        void Say(string text, float duration)
        {
            if (message == null) return;
            message.text = text;
            messageTimer = duration;
        }

        // ---------- Loop ----------
        void Update()
        {
            if (session == null || finished) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);

            if (!paused && !session.IsOver)
                session.Tick(dt * speed * GameData.HoursPerDay / GameData.SecondsPerDay);

            menuConfirmTimer -= dt;
            menuText.text = menuConfirmTimer > 0f ? "YAKIN?" : "MENU";

            messageTimer -= dt;
            if (messageTimer <= 0f) message.text = "";

            RefreshAll();

            if (!session.IsOver) return;
            Say(session.DoneCount == session.Tasks.Count ? "Semua tugas selesai!" : "Waktu habis!", 9999f);
            endTimer -= dt;
            if (endTimer <= 0f)
            {
                finished = true;
                App.FinishWeek(session.BuildResult());
            }
        }

        void RefreshHand()
        {
            var cards = session.GetHand();
            for (int i = 0; i < hand.Count; i++)
                hand[i].Bind(i < cards.Count ? cards[i] : null);
        }

        void RefreshAll()
        {
            for (int i = 0; i < desks.Count; i++)
                desks[i].Refresh(dragging, panel.SelectedIndex == i);
            panel.Refresh();

            pauseIcon.SetActive(!paused);
            playIcon.SetActive(paused);

            for (int d = 0; d < GameData.Days; d++)
            {
                bool done = session.DayFinished[d];
                int count = done ? session.DoneAtDayEnd[d] : session.DoneCount;
                dayTexts[d].text = "Hari " + (d + 1) + "\nTarget " +
                                   (done || d == session.CurrentDay ? count + "/" : "") + session.TargetForDay(d);
                dayBoxes[d].color = done ? (session.DayMet[d] ? Theme.Good : Theme.Bad)
                                  : d == session.CurrentDay ? Theme.Paper : Theme.Light;
                UIFactory.SetBar(dayFills[d], (session.ElapsedHours - d * GameData.HoursPerDay) / GameData.HoursPerDay);
            }

            info.text = "Minggu " + (App.Campaign.WeekIndex + 1) + " / " + App.Campaign.Weeks.Count +
                        "\nUang: " + App.Campaign.Money +
                        "\nSelesai: " + session.DoneCount + " / " + session.Tasks.Count;

            RefreshDrawer();
        }

        void RefreshDrawer()
        {
            // Geser panel masuk / keluar layar, sisakan tombol tab
            var pos = drawer.anchoredPosition;
            float target = drawerOpen ? 0f : -370f;
            pos.x = Mathf.Lerp(pos.x, target, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime));
            drawer.anchoredPosition = pos;
            drawerTab.text = drawerOpen ? "<" : ">";

            // Kelompokkan tugas yang namanya sama
            var titles = new List<TaskTemplate>();
            foreach (var t in session.Week.Tasks)
                if (!titles.Contains(t)) titles.Add(t);

            string text = "";
            foreach (var template in titles)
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
            drawerText.text = text;
        }
    }
}
