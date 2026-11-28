using System;
using System.Collections.Generic;

namespace MangaStudio.Core
{
    public class WeekResult
    {
        public bool Success;
        public int Done, Total, MatchedCount, DaysMet;
        public int TaskIncome, DailyBonus, EarlyBonus, Stars;
        public int Income { get { return TaskIncome + DailyBonus + EarlyBonus; } }
    }

    // Simulasi satu minggu (5 hari). Tidak memakai UnityEngine supaya mudah diuji.
    public class WeekSession
    {
        const float Eps = 0.0001f;

        public readonly Week Week;
        public readonly List<Worker> Workers = new List<Worker>();
        public readonly List<TaskCard> Tasks = new List<TaskCard>();
        public readonly bool[] DayFinished = new bool[GameData.Days];
        public readonly bool[] DayMet = new bool[GameData.Days];
        public readonly int[] DoneAtDayEnd = new int[GameData.Days];

        public float ElapsedHours { get; private set; }
        public bool IsOver { get; private set; }

        public event Action<Worker, TaskCard> TaskCompleted;

        public static float TotalHours { get { return GameData.Days * GameData.HoursPerDay; } }

        public WeekSession(Week week, IList<Employee> drawn, Random rng)
        {
            Week = week;
            foreach (var e in drawn) Workers.Add(new Worker(e));

            // Kocok urutan kartu tugas
            var order = new List<TaskTemplate>(week.Tasks);
            Campaign.Shuffle(order, rng);
            for (int i = 0; i < order.Count; i++) Tasks.Add(new TaskCard(i, order[i]));
        }

        // Hari yang sedang berjalan, 0 - 4
        public int CurrentDay
        {
            get { return Math.Min(GameData.Days - 1, (int)((ElapsedHours + Eps) / GameData.HoursPerDay)); }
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

        // Jumlah tugas (kumulatif) yang harus sudah selesai di akhir hari tersebut.
        public int TargetForDay(int day)
        {
            if (day >= GameData.Days - 1) return Tasks.Count;
            return Tasks.Count * (day + 1) * 4 / (GameData.Days * 5);
        }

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
            float speed = GameData.SkillSpeed(e.Skill);
            return e.Role == t.Role ? speed : speed * GameData.MismatchSpeed;
        }

        public bool Assign(int workerIndex, int taskUid)
        {
            if (IsOver || workerIndex < 0 || workerIndex >= Workers.Count) return false;
            if (taskUid < 0 || taskUid >= Tasks.Count) return false;

            var worker = Workers[workerIndex];
            var task = Tasks[taskUid];
            if (!worker.IsIdle || task.State != TaskState.Waiting) return false;

            task.State = TaskState.Working;
            task.Progress = 0f;
            task.Matched = worker.Data.Role == task.Template.Role;
            worker.Current = task;
            return true;
        }

        // Batalkan: kartu kembali ke antrean dan progresnya hangus.
        public bool Cancel(int workerIndex)
        {
            if (IsOver || workerIndex < 0 || workerIndex >= Workers.Count) return false;
            var worker = Workers[workerIndex];
            if (worker.IsIdle) return false;

            worker.Current.State = TaskState.Waiting;
            worker.Current.Progress = 0f;
            worker.Current = null;
            return true;
        }

        // Majukan waktu. Dipecah tepat di setiap tugas selesai dan pergantian hari.
        public void Tick(float hours)
        {
            while (hours > Eps && !IsOver)
            {
                int day = CurrentDay;
                float dayEnd = (day + 1) * GameData.HoursPerDay;
                float step = Math.Min(hours, dayEnd - ElapsedHours);

                foreach (var w in Workers)
                {
                    if (w.IsIdle) continue;
                    float need = (w.Current.Template.Hours - w.Current.Progress) / WorkSpeed(w.Data, w.Current.Template);
                    step = Math.Min(step, Math.Max(need, Eps));
                }

                ElapsedHours += step;
                hours -= step;

                foreach (var w in Workers)
                {
                    if (w.IsIdle) continue;
                    var task = w.Current;
                    task.Progress += step * WorkSpeed(w.Data, task.Template);
                    if (task.Progress < task.Template.Hours - 0.001f) continue;

                    task.Progress = task.Template.Hours;
                    task.State = TaskState.Done;
                    w.Current = null;
                    if (TaskCompleted != null) TaskCompleted(w, task);
                }

                bool allDone = DoneCount == Tasks.Count;
                if (ElapsedHours >= dayEnd - Eps)
                {
                    ElapsedHours = dayEnd;
                    FinishDay(day);
                }

                if (allDone)
                {
                    // Selesai lebih cepat: sisa hari dianggap memenuhi target
                    for (int d = 0; d < GameData.Days; d++)
                        if (!DayFinished[d]) FinishDay(d);
                    IsOver = true;
                }
                else if (ElapsedHours >= TotalHours - Eps)
                {
                    IsOver = true;
                }
            }
        }

        void FinishDay(int day)
        {
            DayFinished[day] = true;
            DoneAtDayEnd[day] = DoneCount;
            DayMet[day] = DoneAtDayEnd[day] >= TargetForDay(day);
        }

        public WeekResult BuildResult()
        {
            var r = new WeekResult { Total = Tasks.Count, Done = DoneCount };
            r.Success = r.Done == r.Total;

            foreach (var t in Tasks)
            {
                if (t.State != TaskState.Done) continue;
                if (t.Matched) r.MatchedCount++;
                r.TaskIncome += t.Matched ? t.Template.Pay : (int)(t.Template.Pay * GameData.MismatchPayRate);
            }

            for (int d = 0; d < GameData.Days; d++) if (DayMet[d]) r.DaysMet++;
            r.DailyBonus = r.DaysMet * GameData.DailyTargetBonus;

            if (r.Success)
            {
                float spare = Math.Max(0f, TotalHours - ElapsedHours);
                r.EarlyBonus = (int)(spare * GameData.EarlyBonusPerHour);
                r.Stars = 1;
                if (r.MatchedCount >= r.Total * GameData.StarMatchRatio) r.Stars++;
                if (spare >= GameData.StarSpareHours) r.Stars++;
            }
            return r;
        }
    }
}
