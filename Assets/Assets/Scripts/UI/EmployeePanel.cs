using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Panel detail karyawan (sesuai mockup "UI Karyawan")
    public class EmployeePanel : MonoBehaviour, IDropHandler
    {
        public Image foto;
        public Text nama;
        public Image latarRole;
        public Text role;
        public Text teksKosong;
        public GameObject isiTugas;
        public KartuTugasView kartu;
        public Image isiBar;
        public Button tombolBatal;
        public Button tombolTutup;

        GameplayScreen screen;
        Worker worker;
        int index = -1;

        public int SelectedIndex { get { return index; } }

        public void Init(GameplayScreen owner)
        {
            screen = owner;
            tombolBatal.onClick.AddListener(() => screen.CancelTask(index));
            tombolTutup.onClick.AddListener(() => screen.SelectWorker(-1));
        }

        public void Open(Worker w, int seat, Sprite gambar)
        {
            worker = w;
            index = seat;
            gameObject.SetActive(true);
            foto.sprite = gambar;
            nama.text = w.Data.Name;
            role.text = w.Data.Role.ToString();
            latarRole.color = Theme.RoleColor(w.Data.Role);
            Refresh();
        }

        public void Close()
        {
            worker = null;
            index = -1;
            gameObject.SetActive(false);
        }

        public void Refresh()
        {
            if (worker == null) return;
            var task = worker.Current;
            teksKosong.gameObject.SetActive(task == null);
            isiTugas.SetActive(task != null);
            if (task == null) return;
            kartu.Gambar(task);
            isiBar.rectTransform.anchorMax = new Vector2(task.Progress01, 1f);
            isiBar.color = task.Template.Role == worker.Data.Role ? Theme.Good : Theme.Warn;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (index < 0 || eventData.pointerDrag == null) return;
            var card = eventData.pointerDrag.GetComponent<KartuTugasView>();
            if (card != null && card.Dragged != null) screen.TryAssign(index, card.Dragged);
        }
    }
}
