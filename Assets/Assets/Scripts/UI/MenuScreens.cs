using MangaStudio.Core;
using UnityEngine;

namespace MangaStudio.UI
{
    public class MainMenuScreen : ScreenBase
    {
        public void Build()
        {
            var title = UIFactory.Label(Root, "MANGA STUDIO TYCOON", 96, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(title, 0, 270, 1600, 130);

            var sub = UIFactory.Label(Root, "Berikan tugas yang tepat kepada orang yang tepat.", 36, Theme.Light);
            UIFactory.Place(sub, 0, 170, 1400, 60);

            var play = UIFactory.Button(Root, "MULAI", 40, Theme.Card, Theme.TextLight, App.NewGame);
            UIFactory.Place(play, 0, 20, 420, 100);

            var quit = UIFactory.Button(Root, "KELUAR", 32, Theme.Dark, Theme.TextLight, App.Quit);
            UIFactory.Place(quit, 0, -110, 420, 84);

            var how = UIFactory.Label(Root,
                "1. Pilih 10 kartu karyawan untuk deck-mu.\n" +
                "2. Tiap minggu, 4 karyawan keluar secara acak.\n" +
                "3. Seret kartu tugas ke karyawan. Speciality cocok = cepat dan bayaran penuh.\n" +
                "4. Selesaikan semua tugas sebelum hari ke-5 berakhir.",
                28, Theme.TextLight);
            UIFactory.Place(how, 0, -320, 1500, 200);
        }
    }

    public class ResultScreen : ScreenBase
    {
        public void Build(string title, WeekResult r)
        {
            var box = UIFactory.Panel(Root, "Box", Theme.Dark, true);
            UIFactory.Place(box, 0, 0, 900, 860);

            var head = UIFactory.Label(box, title, 34, Theme.Light);
            UIFactory.Place(head, 0, 370, 840, 50);

            var status = UIFactory.Label(box, r.Success ? "DEADLINE TERPENUHI!" : "DEADLINE TERLEWAT",
                                         56, r.Success ? Theme.Good : Theme.Bad, TextAnchor.MiddleCenter, true);
            UIFactory.Place(status, 0, 295, 860, 80);

            UIFactory.Pips(box, 0, 205, r.Stars, 3, 64, Theme.Warn);

            string detail =
                "Tugas selesai: " + r.Done + " / " + r.Total + "\n" +
                "Dikerjakan orang yang tepat: " + r.MatchedCount + " / " + r.Done + "\n" +
                "Target harian tercapai: " + r.DaysMet + " / " + GameData.Days + "\n\n";
            if (r.Success)
            {
                detail += "Bayaran tugas: " + r.TaskIncome + "\n" +
                          "Bonus harian: " + r.DailyBonus + "\n" +
                          "Bonus selesai cepat: " + r.EarlyBonus + "\n" +
                          "Pendapatan minggu ini: " + r.Income + "\n\n" +
                          "Total uang studio: " + App.Campaign.Money;
            }
            else
            {
                detail += "Pendapatan minggu gagal tidak disimpan.\nUlangi minggu ini dengan gacha baru.";
            }
            var body = UIFactory.Label(box, detail, 32, Theme.TextLight);
            UIFactory.Place(body, 0, -60, 840, 420);

            string next = !r.Success ? "ULANGI MINGGU" : App.Campaign.IsFinished ? "HASIL AKHIR" : "MINGGU BERIKUTNYA";
            var nextButton = UIFactory.Button(box, next, 32, Theme.Accent, Theme.TextLight, () =>
            {
                if (App.Campaign.IsFinished) App.ShowFinal();
                else App.ShowGacha();
            });
            UIFactory.Place(nextButton, 190, -355, 380, 86);

            var menu = UIFactory.Button(box, "MENU UTAMA", 28, Theme.CardAlt, Theme.TextLight, App.ShowMainMenu);
            UIFactory.Place(menu, -220, -355, 300, 86);
        }
    }

    public class FinalScreen : ScreenBase
    {
        public void Build()
        {
            var title = UIFactory.Label(Root, "STUDIOMU SUKSES!", 90, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(title, 0, 220, 1600, 130);

            int maxStars = App.Campaign.Weeks.Count * 3;
            var info = UIFactory.Label(Root,
                "Semua chapter terbit tepat waktu.\n\n" +
                "Total uang: " + App.Campaign.Money + "\n" +
                "Total bintang: " + App.Campaign.Stars + " / " + maxStars,
                44, Theme.Light);
            UIFactory.Place(info, 0, 10, 1200, 260);

            var again = UIFactory.Button(Root, "MAIN LAGI", 36, Theme.Card, Theme.TextLight, App.NewGame);
            UIFactory.Place(again, 0, -210, 420, 96);

            var menu = UIFactory.Button(Root, "MENU UTAMA", 30, Theme.Dark, Theme.TextLight, App.ShowMainMenu);
            UIFactory.Place(menu, 0, -330, 420, 80);
        }
    }
}
