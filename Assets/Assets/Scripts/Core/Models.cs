namespace MangaStudio.Core
{
    // Speciality karyawan. Tiap tugas butuh satu speciality.
    public enum Role { Penulis, Sketser, Inker, Toner }

    // Data tetap satu kartu karyawan.
    public class Employee
    {
        public readonly int Id;
        public readonly string Name;
        public readonly Role Role;
        public readonly int Skill; // 1 - 3

        public Employee(int id, string name, Role role, int skill)
        {
            Id = id;
            Name = name;
            Role = role;
            Skill = skill;
        }
    }

    // Cetakan sebuah jenis tugas.
    public class TaskTemplate
    {
        public readonly string Title;
        public readonly Role Role;
        public readonly float Hours; // jam kerja kalau dikerjakan orang yang cocok (skill 1)
        public readonly int Pay;

        public TaskTemplate(string title, Role role, float hours, int pay)
        {
            Title = title;
            Role = role;
            Hours = hours;
            Pay = pay;
        }
    }

    public enum TaskState { Waiting, Working, Done }

    // Satu kartu tugas yang sedang dimainkan di sebuah minggu.
    public class TaskCard
    {
        public readonly int Uid;
        public readonly TaskTemplate Template;
        public TaskState State = TaskState.Waiting;
        public float Progress;  // jam kerja yang sudah terkumpul
        public bool Matched;    // dikerjakan oleh speciality yang tepat?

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

    // Karyawan yang terpilih gacha dan duduk di meja pada minggu ini.
    public class Worker
    {
        public readonly Employee Data;
        public TaskCard Current; // null = menganggur

        public Worker(Employee data) { Data = data; }
        public bool IsIdle { get { return Current == null; } }
    }

    public class Week
    {
        public readonly string Title;
        public readonly TaskTemplate[] Tasks;

        public Week(string title, TaskTemplate[] tasks)
        {
            Title = title;
            Tasks = tasks;
        }
    }
}
