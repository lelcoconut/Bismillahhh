using System.Collections.Generic;

namespace MangaStudio.Core
{
    // Angka aturan game. Daftar karyawan dan tugas di sini hanya isi awal:
    // setelah scene dibuat, ubah lewat Inspector objek GameManager.
    public static class GameData
    {
        public const int DeckSize = 10;          // kartu yang dipilih pemain
        public const int DrawCount = 4;          // karyawan yang keluar tiap hari
        public const int HandSize = 5;           // kartu tugas yang tampil di bawah
        public const int Days = 5;
        public const float HoursPerDay = 8f;
        public const float MismatchSpeed = 0.4f; // kecepatan kalau role tidak cocok
        public const int CopiesPerTask = 4;      // jumlah kartu untuk tiap jenis tugas

        // Batas minimal jumlah tugas selesai untuk tiap peringkat (di bawah MinB = C)
        public const int MinB = 12;
        public const int MinA = 16;
        public const int MinS = 19;
        public const int MinSS = 22;

        public static readonly string[] Grades = { "C", "B", "A", "S", "SS" };
        static readonly int[] GradeMinimum = { 0, MinB, MinA, MinS, MinSS };

        public static int GradeIndex(int tasksDone)
        {
            int index = 0;
            for (int i = 1; i < GradeMinimum.Length; i++)
                if (tasksDone >= GradeMinimum[i]) index = i;
            return index;
        }

        public static string GradeFor(int tasksDone) { return Grades[GradeIndex(tasksDone)]; }
        public static int MinimumFor(int gradeIndex) { return GradeMinimum[gradeIndex]; }

        public static List<Employee> CreateEmployeePool()
        {
            // Urutan: 4 per role (layar pilih kartu menampilkan 8 kartu per baris)
            string[] names =
            {
                "Sari", "Bima", "Nadia", "Yoga",
                "Rani", "Dimas", "Putri", "Arif",
                "Kenji", "Wulan", "Fajar", "Mega",
                "Hana", "Reza", "Lestari", "Gilang"
            };
            var pool = new List<Employee>();
            for (int i = 0; i < names.Length; i++)
                pool.Add(new Employee(i, names[i], (Role)(i / 4)));
            return pool;
        }

        public static List<TaskTemplate> CreateTaskTemplates()
        {
            return new List<TaskTemplate>
            {
                new TaskTemplate("Tulis Naskah",    Role.Penulis, 7f),
                new TaskTemplate("Poles Dialog",    Role.Penulis, 4f),
                new TaskTemplate("Buat Storyboard", Role.Sketser, 7f),
                new TaskTemplate("Sketsa Karakter", Role.Sketser, 5f),
                new TaskTemplate("Tinta Halaman",   Role.Inker,   7f),
                new TaskTemplate("Rapikan Garis",   Role.Inker,   4f),
                new TaskTemplate("Pasang Tone",     Role.Toner,   5f),
                new TaskTemplate("Gambar Latar",    Role.Toner,   6f),
            };
        }
    }
}
