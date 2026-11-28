using System.Collections.Generic;

namespace MangaStudio.Core
{
    // SEMUA angka keseimbangan game ada di file ini. Ubah di sini kalau mau balancing.
    public static class GameData
    {
        public const int DeckSize = 10;        // kartu yang dipilih sebelum stage 1
        public const int DrawCount = 4;        // karyawan yang keluar tiap minggu
        public const int HandSize = 5;         // kartu tugas yang tampil di bawah
        public const int Days = 5;             // deadline
        public const float HoursPerDay = 8f;
        public const float SecondsPerDay = 20f; // lama 1 hari (detik nyata) pada kecepatan x1

        public const float MismatchSpeed = 0.4f;     // kecepatan kalau speciality tidak cocok
        public const float MismatchPayRate = 0.5f;   // bayaran kalau speciality tidak cocok
        public const int DailyTargetBonus = 50;
        public const int EarlyBonusPerHour = 10;
        public const float StarMatchRatio = 0.7f;    // bintang ke-2
        public const float StarSpareHours = 4f;      // bintang ke-3

        public static float SkillSpeed(int skill)
        {
            if (skill >= 3) return 1.5f;
            if (skill == 2) return 1.25f;
            return 1f;
        }

        public static List<Employee> CreateEmployeePool()
        {
            return new List<Employee>
            {
                new Employee(0,  "Sari",   Role.Penulis, 3),
                new Employee(1,  "Bima",   Role.Penulis, 2),
                new Employee(2,  "Nadia",  Role.Penulis, 1),
                new Employee(3,  "Yoga",   Role.Penulis, 1),

                new Employee(4,  "Rani",   Role.Sketser, 3),
                new Employee(5,  "Dimas",  Role.Sketser, 2),
                new Employee(6,  "Putri",  Role.Sketser, 1),
                new Employee(7,  "Arif",   Role.Sketser, 1),

                new Employee(8,  "Kenji",  Role.Inker, 3),
                new Employee(9,  "Wulan",  Role.Inker, 2),
                new Employee(10, "Fajar",  Role.Inker, 1),
                new Employee(11, "Mega",   Role.Inker, 1),

                new Employee(12, "Hana",   Role.Toner, 3),
                new Employee(13, "Reza",   Role.Toner, 2),
                new Employee(14, "Lestari",Role.Toner, 1),
                new Employee(15, "Gilang", Role.Toner, 1),
            };
        }

        public static List<Week> CreateWeeks()
        {
            // Judul, speciality, jam kerja, bayaran
            var naskah    = new TaskTemplate("Tulis Naskah",    Role.Penulis, 8f,  120);
            var dialog    = new TaskTemplate("Poles Dialog",    Role.Penulis, 5f,  80);
            var storyboard= new TaskTemplate("Buat Storyboard", Role.Sketser, 8f,  120);
            var karakter  = new TaskTemplate("Sketsa Karakter", Role.Sketser, 6f,  90);
            var tinta     = new TaskTemplate("Tinta Halaman",   Role.Inker,   9f,  130);
            var garis     = new TaskTemplate("Rapikan Garis",   Role.Inker,   5f,  80);
            var tone      = new TaskTemplate("Pasang Tone",     Role.Toner,   7f,  110);
            var latar     = new TaskTemplate("Gambar Latar",    Role.Toner,   8f,  120);
            var cover     = new TaskTemplate("Ilustrasi Cover", Role.Sketser, 12f, 220);
            var klimaks   = new TaskTemplate("Naskah Klimaks",  Role.Penulis, 12f, 220);

            return new List<Week>
            {
                new Week("Chapter Perdana", new[]
                {
                    naskah, dialog, storyboard, karakter, tinta, garis, tone, latar
                }),
                new Week("Mulai Dikenal", new[]
                {
                    naskah, dialog, storyboard, karakter, karakter, tinta, garis, tone, latar, cover
                }),
                new Week("Serialisasi", new[]
                {
                    naskah, naskah, dialog, storyboard, karakter, tinta, tinta, garis, tone, latar, latar, cover
                }),
                new Week("Edisi Spesial", new[]
                {
                    klimaks, naskah, dialog, storyboard, storyboard, karakter,
                    tinta, tinta, garis, tone, tone, latar, cover
                }),
            };
        }
    }
}
