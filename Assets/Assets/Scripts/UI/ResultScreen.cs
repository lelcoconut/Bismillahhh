using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Peringkat akhir C / B / A / S / SS
    public class ResultScreen : MonoBehaviour
    {
        public Text peringkat;
        public Text jumlah;
        public Text perHari;
        public Text keterangan;
        public Button tombolLagi;
        public Button tombolMenu;

        GameManager game;

        public void Init(GameManager manager)
        {
            game = manager;
            tombolLagi.onClick.AddListener(game.ShowDeck);
            tombolMenu.onClick.AddListener(game.BackToMenu);
        }

        public void Open(GameSession session)
        {
            gameObject.SetActive(true);
            peringkat.text = session.Grade;
            jumlah.text = "Tugas selesai: " + session.DoneCount + " / " + session.Tasks.Count;

            string days = "";
            for (int d = 0; d < GameData.Days; d++) days += "Hari " + (d + 1) + ": " + session.DonePerDay[d] + "     ";
            perHari.text = days.Trim();

            string table = "";
            for (int i = GameData.Grades.Length - 1; i >= 0; i--)
            {
                string range = i == 0 ? "di bawah " + GameData.MinB : "minimal " + GameData.MinimumFor(i);
                table += GameData.Grades[i] + "  :  " + range + " tugas\n";
            }
            keterangan.text = table;
            tombolMenu.gameObject.SetActive(game.HasMenuScene);
        }
    }
}
