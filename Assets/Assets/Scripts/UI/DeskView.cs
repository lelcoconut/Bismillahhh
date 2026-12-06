using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Prefab Meja: satu karyawan di mejanya. Seperti musuh di Slay the Spire:
    // gelembung "niat" di atas kepala menunjukkan tugasnya, bar di bawah menunjukkan progres.
    public class DeskView : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public Image bidangKlik;
        public Image wajah;
        public Image papanNama;
        public Text nama;
        public GameObject gelembung;
        public Image latarGelembung;
        public Text teksTugas;
        public Text teksPersen;
        public Button tombolBatal;
        public GameObject bar;
        public Image isiBar;
        public Image garis;

        GameplayScreen screen;
        int index;
        Worker worker;
        float dasarY;
        bool dasarSiap;

        public void Init(GameplayScreen owner, int seat)
        {
            screen = owner;
            index = seat;
            tombolBatal.onClick.AddListener(() => screen.CancelTask(index));
        }

        // worker null = meja kosong
        public void SetWorker(Worker w, Sprite foto)
        {
            worker = w;
            bool ada = w != null;
            bidangKlik.raycastTarget = ada;
            wajah.gameObject.SetActive(ada);
            papanNama.gameObject.SetActive(ada);
            gelembung.SetActive(ada);
            bar.SetActive(ada);
            garis.color = Color.clear;
            if (!ada) return;
            wajah.sprite = foto;
            papanNama.color = Theme.RoleColor(w.Data.Role);
            nama.text = w.Data.Name + " - " + RoleInfo.Name(w.Data.Speciality);
        }

        public void Refresh(TaskCard dragging, bool hovered)
        {
            if (worker == null) return;
            var task = worker.Current;

            if (task != null)
            {
                bool cocok = worker.Data.Matches(task.Template);
                teksTugas.text = task.Template.Title;
                teksPersen.text = (int)(task.Progress01 * 100f) + "%";
                latarGelembung.color = Theme.RoleColor(task.Template.Role);
                isiBar.rectTransform.anchorMax = new Vector2(task.Progress01, 1f);
                isiBar.color = cocok ? Theme.Good : Theme.Warn;
            }
            else
            {
                teksTugas.text = "Menganggur";
                teksPersen.text = "zZ";
                latarGelembung.color = Theme.CardAlt;
                isiBar.rectTransform.anchorMax = new Vector2(0f, 1f);
            }
            tombolBatal.gameObject.SetActive(task != null);

            // Saat kartu diseret: hijau = speciality cocok, kuning = kurang cocok. Terang kalau sedang dibidik.
            if (dragging != null && task == null)
            {
                var warna = worker.Data.Matches(dragging.Template) ? Theme.Good : Theme.Warn;
                warna.a = hovered ? 1f : 0.4f;
                garis.color = warna;
            }
            else garis.color = Color.clear;
        }

        // Karyawan bergoyang pelan seperti karakter di Slay the Spire (lebih cepat saat bekerja)
        void Update()
        {
            if (worker == null) return;
            var rect = wajah.rectTransform;
            var pos = rect.anchoredPosition;
            if (!dasarSiap)
            {
                dasarY = pos.y;
                dasarSiap = true;
            }
            bool kerja = worker.Current != null;
            pos.y = dasarY + Mathf.Sin(Time.unscaledTime * (kerja ? 9f : 2.2f) + index * 1.7f) * (kerja ? 4f : 3f);
            rect.anchoredPosition = pos;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (worker == null || eventData.pointerDrag == null) return;
            var card = eventData.pointerDrag.GetComponent<KartuTugasView>();
            if (card != null && card.Dragged != null) screen.TryAssign(index, card.Dragged);
        }

        public void OnPointerEnter(PointerEventData eventData) { if (screen != null) screen.SetHover(index, true); }
        public void OnPointerExit(PointerEventData eventData) { if (screen != null) screen.SetHover(index, false); }
    }
}
