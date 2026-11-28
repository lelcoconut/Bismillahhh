using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Meja + karyawan. Menerima kartu tugas (drop) dan bisa diklik untuk lihat detail.
    public class DeskView : MonoBehaviour, IDropHandler, IPointerClickHandler
    {
        GameplayScreen screen;
        int index;
        Worker worker;
        Image outline;
        RectTransform barFill;
        GameObject bar;
        Text status;

        public static DeskView Create(GameplayScreen screen, Transform parent, Vector2 pos, Worker worker, int index)
        {
            var rt = UIFactory.Panel(parent, "Desk", Color.clear);
            UIFactory.Place(rt, pos.x, pos.y, 270, 310);
            var view = rt.gameObject.AddComponent<DeskView>();
            view.screen = screen;
            view.worker = worker;
            view.index = index;
            view.Build(rt);
            return view;
        }

        void Build(RectTransform rt)
        {
            var chair = UIFactory.Picture(rt, "Chair", Art.Chair);
            UIFactory.Place(chair, 0, 20, 96, 128);

            if (worker != null)
            {
                var face = UIFactory.Picture(rt, "Face", Art.Face(worker.Data));
                UIFactory.Place(face, 0, 52, 96, 96);
            }

            var desk = UIFactory.Picture(rt, "Table", Art.Desk);
            UIFactory.Place(desk, 0, -40, 192, 128);

            if (worker == null) return; // meja kosong

            GetComponent<Image>().raycastTarget = true;

            var plate = UIFactory.Panel(rt, "Name", Theme.RoleColor(worker.Data.Role), true);
            UIFactory.Place(plate, 0, 132, 250, 34);
            var name = UIFactory.Label(plate, worker.Data.Name + " - " + worker.Data.Role, 21, Color.white,
                                       TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(name.rectTransform);

            barFill = UIFactory.Bar(rt, 0, 104, 220, 12, Theme.Good);
            bar = barFill.parent.gameObject;

            status = UIFactory.Label(rt, "", 20, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(status, 0, -125, 270, 30);

            var frame = UIFactory.Panel(rt, "Outline", Color.clear);
            UIFactory.Stretch(frame);
            outline = frame.GetComponent<Image>();
            outline.sprite = Art.Outline;
            outline.type = Image.Type.Sliced;
        }

        public void Refresh(TaskCard dragging, bool selected)
        {
            if (worker == null) return;
            var task = worker.Current;

            bar.SetActive(task != null);
            if (task != null)
            {
                UIFactory.SetBar(barFill, task.Progress01);
                barFill.GetComponent<Image>().color = task.Matched ? Theme.Good : Theme.Warn;
                status.text = task.Template.Title;
                status.color = Theme.TextLight;
            }
            else
            {
                status.text = "Menganggur";
                status.color = Theme.Warn;
            }

            // Saat kartu diseret: hijau = cocok, kuning = kurang cocok
            if (dragging != null && task == null)
                outline.color = dragging.Template.Role == worker.Data.Role ? Theme.Good : Theme.Warn;
            else
                outline.color = selected ? Theme.Select : Color.clear;
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (worker == null || eventData.pointerDrag == null) return;
            var card = eventData.pointerDrag.GetComponent<TaskCardView>();
            if (card != null && card.Dragged != null) screen.TryAssign(index, card.Dragged);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (worker != null) screen.SelectWorker(index);
        }
    }
}
