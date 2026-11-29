namespace MangaStudio.Core
{
    // Role karyawan. Tiap tugas butuh satu role.
    public enum Role { Penulis, Sketser, Inker, Toner }

    // Satu kartu karyawan.
    public class Employee
    {
        public readonly int Id;
        public readonly string Name;
        public readonly Role Role;

        public Employee(int id, string name, Role role)
        {
            Id = id;
            Name = name;
            Role = role;
        }
    }

    // Jenis tugas.
    public class TaskTemplate
    {
        public readonly string Title;
        public readonly Role Role;
        public readonly float Hours; // jam kerja kalau dikerjakan role yang cocok

        public TaskTemplate(string title, Role role, float hours)
        {
            Title = title;
            Role = role;
            Hours = hours;
        }
    }

    public enum TaskState { Waiting, Working, Done }

    // Satu kartu tugas yang sedang dimainkan.
    public class TaskCard
    {
        public readonly int Uid;
        public readonly TaskTemplate Template;
        public TaskState State = TaskState.Waiting;
        public float Progress;      // jam kerja yang terkumpul (tersimpan antar hari)
        public string LastWorker;
        public int LastWorkedDay = -1;
        public int DoneDay = -1;

        internal float SavedProgress; // progres saat dibagikan, dipakai kalau dibatalkan

        public TaskCard(int uid, TaskTemplate template)
        {
            Uid = uid;
            Template = template;
        }

        public float Progress01
        {
            get
            {
                float p = Progress / Template.Hours;
                return p > 1f ? 1f : p;
            }
        }
    }

    // Karyawan yang terpilih dan duduk di meja pada hari ini.
    public class Worker
    {
        public readonly Employee Data;
        public TaskCard Current; // null = menganggur

        public Worker(Employee data) { Data = data; }
        public bool IsIdle { get { return Current == null; } }
    }
}
