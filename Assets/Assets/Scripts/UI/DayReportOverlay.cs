using System;
using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Akhir hari: apa yang sudah dan belum dikerjakan
    public class DayReportOverlay : MonoBehaviour
    {
        const int MaxLines = 14;

        public Text judul;
        public Text judulSelesai;
        public Text daftarSelesai;
        public Text judulBelum;
        public Text daftarBelum;
        public Text ringkasan;
        public Text teksTombol;
        public Button tombolLanjut;

        Action onContinue;

        public void Init()
        {
            tombolLanjut.onClick.AddListener(() =>
            {
                var action = onContinue;
                if (action == null) return;
                onContinue = null;
                gameObject.SetActive(false);
                action();
            });
        }

        public void Show(DayReport report, Action next)
        {
            onContinue = next;
            gameObject.SetActive(true);
            judul.text = "HASIL HARI " + (report.Day + 1);

            var done = new List<string>();
            foreach (var t in report.DoneToday) done.Add(t.Template.Title + " - " + t.LastWorker);
            judulSelesai.text = "SELESAI HARI INI (" + done.Count + ")";
            daftarSelesai.text = Lines(done, "Belum ada tugas yang selesai hari ini.");

            var left = new List<string>();
            foreach (var t in report.InProgress)
                left.Add(t.Template.Title + "  " + (int)(t.Progress01 * 100f) + "%");
            if (report.UntouchedCount > 0) left.Add(report.UntouchedCount + " tugas belum disentuh");
            judulBelum.text = "BELUM SELESAI (" + (report.Total - report.TotalDone) + ")";
            daftarBelum.text = Lines(left, "Tidak ada. Semua tugas beres!");

            ringkasan.text = "Total selesai: " + report.TotalDone + " / " + report.Total +
                             "      Peringkat sementara: " + GameData.GradeFor(report.TotalDone);
            teksTombol.text = report.IsLast ? "LIHAT PERINGKAT" : "LANJUT KE HARI " + (report.Day + 2);
        }

        static string Lines(List<string> lines, string whenEmpty)
        {
            if (lines.Count == 0) return whenEmpty;
            if (lines.Count > MaxLines)
            {
                int hidden = lines.Count - (MaxLines - 1);
                lines.RemoveRange(MaxLines - 1, hidden);
                lines.Add("... dan " + hidden + " baris lagi");
            }
            return string.Join("\n", lines.ToArray());
        }
    }
}
