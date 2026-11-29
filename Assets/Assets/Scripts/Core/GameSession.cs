using System;
using System.Collections.Generic;

namespace MangaStudio.Core
{
    // Tahapan satu hari:
    // Planning (bagi tugas) -> Working (produksi) -> Report (hasil hari) -> Planning ... -> Finished
    public enum DayPhase { Planning, Working, Report, Finished }

    public class DayReport
    {
        public int Day;                                              // 0 - 4
        public readonly List<TaskCard> DoneToday = new List<TaskCard>();
        public readonly List<TaskCard> InProgress = new List<TaskCard>();
        public int UntouchedCount, TotalDone, Total;
        public bool IsLast;                                          // hari ke-5 atau tugas habis
    }

    // Satu permainan 5 hari. Tidak memakai UnityEngine supaya mudah diuji.
    public class GameSession
    {
        const float Eps = 0.0001f;

        readonly List<Employee> deck;
        readonly Random rng;

        public readonly List<TaskTemplate> Templates;
        public readonly List<Worker> Workers = new List<Worker>(); // diganti setiap hari
        public readonly List<TaskCard> Tasks = new List<TaskCard>();
        public readonly int[] DonePerDay = new int[GameData.Days];
        public readonly bool[] DayFinished = new bool[GameData.Days];

        public DayPhase Phase { get; private set; }
        public int Day { get; private set; }          // 0 - 4
        public float DayElapsed { get; private set; } // jam yang sudah lewat hari ini
        public DayReport LastReport { get; private set; }

        public event Action<Worker, TaskCard> TaskCompleted;

        public float ElapsedHours { get { return Day * GameData.HoursPerDay + DayElapsed; } }

        public GameSession(IList<Employee> employeeDeck, IList<TaskTemplate> templates, Random random)
        {
            if (employeeDeck.Count != GameData.DeckSize)
                throw new ArgumentException("Deck harus berisi " + GameData.DeckSize + " kartu");
            deck = new List<Employee>(employeeDeck);
            rng = random;
            Templates = new List<TaskTemplate>(templates);

            var order = new List<TaskTemplate>();
            for (int i = 0; i < GameData.CopiesPerTask; i++) order.AddRange(Templates);
            Shuffle(order, rng);
            for (int i = 0; i < order.Count; i++) Tasks.Add(new TaskCard(i, order[i]));

            DrawWorkers();
            Phase = DayPhase.Planning;
        }

        public static void Shuffle<T>(IList<T> list, Random random)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                T tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }

        // Kocok 10 kartu deck, ambil 4 teratas (tidak mungkin dobel).
        void DrawWorkers()
        {
            var shuffled = new List<Employee>(deck);
            Shuffle(shuffled, rng);
            Workers.Clear();
            for (int i = 0; i < GameData.DrawCount; i++) Workers.Add(new Worker(shuffled[i]));
        }

        public int DoneCount
        {
            get
            {
                int n = 0;
                foreach (var t in Tasks) if (t.State == TaskState.Done) n++;
                return n;
            }
        }

        public bool AllDone { get { return DoneCount == Tasks.Count; } }
        public string Grade { get { return GameData.GradeFor(DoneCount); } }

        public List<TaskCard> GetHand()
        {
            var hand = new List<TaskCard>();
            foreach (var t in Tasks)
            {
                if (t.State != TaskState.Waiting) continue;
                hand.Add(t);
                if (hand.Count == GameData.HandSize) break;
            }
            return hand;
        }

        public static float WorkSpeed(Employee e, TaskTemplate t)
        {
            return e.Role == t.Role ? 1f : GameData.MismatchSpeed;
        }

        bool CanManage { get { return Phase == DayPhase.Planning || Phase == DayPhase.Working; } }

        public bool Assign(int workerIndex, int taskUid)
        {
            if (!CanManage || workerIndex < 0 || workerIndex >= Workers.Count) return false;
            if (taskUid < 0 || taskUid >= Tasks.Count) return false;

            var worker = Workers[workerIndex];
            var task = Tasks[taskUid];
            if (!worker.IsIdle || task.State != TaskState.Waiting) return false;

            task.State = TaskState.Working;
            task.SavedProgress = task.Progress;
            worker.Current = task;
            return true;
        }

        // Batalkan: progres sejak dibagikan hangus, progres hari sebelumnya tetap ada.
        public bool Cancel(int workerIndex)
        {
            if (!CanManage || workerIndex < 0 || workerIndex >= Workers.Count) return false;
            var worker = Workers[workerIndex];
            if (worker.IsIdle) return false;

            var task = worker.Current;
            task.State = TaskState.Waiting;
            task.Progress = task.SavedProgress;
            worker.Current = null;
            return true;
        }

        public bool StartShift()
        {
            if (Phase != DayPhase.Planning) return false;
            Phase = DayPhase.Working;
            return true;
        }

        // Majukan waktu. Berhenti tepat saat hari habis atau semua tugas selesai.
        public void Tick(float hours)
        {
            while (hours > Eps && Phase == DayPhase.Working)
            {
                float step = Math.Min(hours, GameData.HoursPerDay - DayElapsed);

                foreach (var w in Workers)
                {
                    if (w.IsIdle) continue;
                    float need = (w.Current.Template.Hours - w.Current.Progress) / WorkSpeed(w.Data, w.Current.Template);
                    step = Math.Min(step, Math.Max(need, Eps));
                }

                DayElapsed += step;
                hours -= step;

                foreach (var w in Workers)
                {
                    if (w.IsIdle) continue;
                    var task = w.Current;
                    task.Progress += step * WorkSpeed(w.Data, task.Template);
                    if (task.Progress < task.Template.Hours - 0.001f) continue;

                    task.Progress = task.Template.Hours;
                    task.State = TaskState.Done;
                    task.DoneDay = Day;
                    task.LastWorkedDay = Day;
                    task.LastWorker = w.Data.Name;
                    DonePerDay[Day]++;
                    w.Current = null;
                    if (TaskCompleted != null) TaskCompleted(w, task);
                }

                if (DayElapsed >= GameData.HoursPerDay - Eps)
                {
                    DayElapsed = GameData.HoursPerDay;
                    EndDay();
                }
                else if (AllDone)
                {
                    EndDay();
                }
            }
        }

        void EndDay()
        {
            // Karyawan pulang: tugas yang belum selesai kembali ke tangan, progres disimpan
            foreach (var w in Workers)
            {
                if (w.IsIdle) continue;
                w.Current.State = TaskState.Waiting;
                w.Current.LastWorkedDay = Day;
                w.Current.LastWorker = w.Data.Name;
                w.Current = null;
            }
            DayFinished[Day] = true;

            var report = new DayReport
            {
                Day = Day,
                Total = Tasks.Count,
                TotalDone = DoneCount,
                IsLast = AllDone || Day >= GameData.Days - 1
            };
            foreach (var t in Tasks)
            {
                if (t.State == TaskState.Done)
                {
                    if (t.DoneDay == Day) report.DoneToday.Add(t);
                }
                else if (t.Progress > 0f) report.InProgress.Add(t);
                else report.UntouchedCount++;
            }
            LastReport = report;
            Phase = DayPhase.Report;
        }

        // Dari layar hasil: lanjut ke hari berikutnya (karyawan diacak lagi) atau selesai.
        public bool Continue()
        {
            if (Phase != DayPhase.Report) return false;
            if (LastReport.IsLast)
            {
                Phase = DayPhase.Finished;
                return true;
            }
            Day++;
            DayElapsed = 0f;
            DrawWorkers();
            Phase = DayPhase.Planning;
            return true;
        }
    }
}
