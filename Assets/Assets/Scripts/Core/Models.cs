namespace MangaStudio.Core
{
    // Role = divisi tim. Ada 3.
    public enum Role { Story, Visual, Editorial }

    // Speciality = keahlian khusus satu karyawan. Ada 10, tiap speciality masuk ke satu Role.
    public enum Speciality
    {
        // Story Division
        StoryWriter, Storyboard,
        // Visual Division
        CharacterDesign, PencillerInker, BackgroundArtist, ScreentoneColorist,
        // Editorial Division
        Producer, Editor, Letterer, Proofreader
    }

    // Hubungan Role dan Speciality, plus nama yang tampil di layar.
    public static class RoleInfo
    {
        public static Role RoleOf(Speciality s)
        {
            switch (s)
            {
                case Speciality.StoryWriter:
                case Speciality.Storyboard:
                    return Role.Story;
                case Speciality.CharacterDesign:
                case Speciality.PencillerInker:
                case Speciality.BackgroundArtist:
                case Speciality.ScreentoneColorist:
                    return Role.Visual;
                default:
                    return Role.Editorial;
            }
        }

        public static string Name(Role r)
        {
            switch (r)
            {
                case Role.Story:  return "Story Division";
                case Role.Visual: return "Visual Division";
                default:          return "Editorial Division";
            }
        }

        public static string Name(Speciality s)
        {
            switch (s)
            {
                case Speciality.StoryWriter:         return "Story Writer";
                case Speciality.Storyboard:          return "Storyboard";
                case Speciality.CharacterDesign:     return "Character Design";
                case Speciality.PencillerInker:      return "Penciller/Inker";
                case Speciality.BackgroundArtist:    return "Background Artist";
                case Speciality.ScreentoneColorist:  return "Screentone/Colorist";
                case Speciality.Producer:            return "Producer";
                case Speciality.Editor:              return "Editor";
                case Speciality.Letterer:            return "Letterer";
                default:                             return "Proofreader";
            }
        }

        // Singkatan 2 huruf untuk gambar di kartu tugas
        public static string Code(Speciality s)
        {
            switch (s)
            {
                case Speciality.StoryWriter:         return "SW";
                case Speciality.Storyboard:          return "SB";
                case Speciality.CharacterDesign:     return "CD";
                case Speciality.PencillerInker:      return "PI";
                case Speciality.BackgroundArtist:    return "BA";
                case Speciality.ScreentoneColorist:  return "SC";
                case Speciality.Producer:            return "PD";
                case Speciality.Editor:              return "ED";
                case Speciality.Letterer:            return "LT";
                default:                             return "PF";
            }
        }
    }

    // Satu kartu karyawan.
    public class Employee
    {
        public readonly int Id;
        public readonly string Name;
        public readonly Speciality Speciality;

        public Employee(int id, string name, Speciality speciality)
        {
            Id = id;
            Name = name;
            Speciality = speciality;
        }

        // Role otomatis ikut dari speciality
        public Role Role { get { return RoleInfo.RoleOf(Speciality); } }

        // Speciality sama dengan yang dibutuhkan tugas = cepat. Selain itu = lambat.
        public bool Matches(TaskTemplate task) { return Speciality == task.Speciality; }
    }

    // Jenis tugas.
    public class TaskTemplate
    {
        public readonly string Title;
        public readonly Speciality Speciality;
        public readonly float Hours; // jam kerja kalau dikerjakan speciality yang cocok

        public TaskTemplate(string title, Speciality speciality, float hours)
        {
            Title = title;
            Speciality = speciality;
            Hours = hours;
        }

        public Role Role { get { return RoleInfo.RoleOf(Speciality); } }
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
