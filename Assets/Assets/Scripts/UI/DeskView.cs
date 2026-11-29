using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Prefab Meja: menerima kartu tugas dan bisa diklik untuk melihat karyawan
    public class DeskView : MonoBehaviour, IDropHandler, IPointerClickHandler
    {
        public Image bidangKlik;
        public Image wajah;
        public Image papanNama;
        public Text nama;
        public GameObject bar;
        public Image isiBar;
        public Text status;
        public Image garis;

        GameplayScreen screen;
        int index;
        Worker worker;

        public void Init(GameplayScreen owner, int seat)
        {
            screen = owner;
            index = seat;
        }

        // worker null = meja kosong
        public void SetWorker(Worker w, Sprite foto)
        {
            worker = w;
            bool ada = w != null;
            bidangKlik.raycastTarget = ada;
            wajah.gameObject.SetActive(ada);
            papanNama.gameObject.SetActive(ada);
            status.gameObject.SetActive(ada);
            bar.SetActive(false);
            garis.color = Color.clear;
            if (!ada) return;
            wajah.sprite = foto;
            papanNama.color = Theme.RoleColor(w.Data.Role);
            nama.text = w.Data.Name + " - " + w.Data.Role;
        }

        public void Refresh(TaskCard dragging, bool selected)
        {
            if (worker == null) return;
            var task = worker.Current;

            bar.SetActive(task != null);
            if (task != null)
            {
                isiBar.rectTransform.anchorMax = new Vector2(task.Progress01, 1f);
                isiBar.color = task.Template.Role == worker.Data.Role ? Theme.Good : Theme.Warn;
                status.text = task.Template.Title + " " + (int)(task.Progress01 * 100f) + "%";
                status.color = Theme.TextLight;
            }
            else
            {
                status.text = "Menganggur";
                status.color = Theme.Warn;
            }

            // Saat kartu diseret: hijau = cocok, kuning = kurang cocok
            if (dragging != null && task == null)
                garis.color = dragging.Template.Role == worker.Data.Role ? Theme.Good : Theme.Warn;
            else
                garis.color = selected ? Theme.Select : Color.clear;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (worker == null || eventData.pointerDrag == null) return;
            var card = eventData.pointerDrag.GetComponent<KartuTugasView>();
            if (card != null && card.Dragged != null) screen.TryAssign(index, card.Dragged);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (worker != null) screen.SelectWorker(index);
        }
    }
}
