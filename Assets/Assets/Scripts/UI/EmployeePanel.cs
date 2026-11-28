using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Panel "UI Karyawan" sesuai mockup: foto, energi, nama, speciality, skill, kartu.
    public class EmployeePanel : MonoBehaviour, IDropHandler
    {
        GameplayScreen screen;
        int index = -1;
        Worker worker;
        TaskCard shown;
        RectTransform cardArea;
        RectTransform cardContent;
        RectTransform barFill;

        public int SelectedIndex { get { return index; } }

        public static EmployeePanel Create(GameplayScreen screen, Transform parent)
        {
            var rt = UIFactory.Panel(parent, "EmployeePanel", Theme.Paper, true);
            UIFactory.Place(rt, -20, 10, 390, 740, 1f, 0.5f);
            rt.GetComponent<Image>().raycastTarget = true;
            var panel = rt.gameObject.AddComponent<EmployeePanel>();
            panel.screen = screen;
            rt.gameObject.SetActive(false);
            return panel;
        }

        public void Open(Worker w, int workerIndex)
        {
            worker = w;
            index = workerIndex;
            gameObject.SetActive(true);
            foreach (Transform child in transform)
            {
                child.gameObject.SetActive(false);
                Destroy(child.gameObject);
            }

            var e = w.Data;
            var photo = UIFactory.Panel(transform, "Photo", Theme.Light, true);
            UIFactory.Place(photo, -45, 255, 200, 180);
            var face = UIFactory.Picture(photo, "Face", Art.Face(e));
            UIFactory.Place(face, 0, 0, 160, 160);

            // Energi baru berupa tampilan; belum memengaruhi gameplay
            var energy = UIFactory.Label(transform, "Energi", 20, Theme.Ink);
            UIFactory.Place(energy, 115, 335, 100, 28);
            for (int i = 0; i < 3; i++)
            {
                var pip = UIFactory.Panel(transform, "Energy", Theme.Good, true);
                UIFactory.Place(pip, 115, 290 - i * 50, 40, 40);
            }

            Chip(e.Name, 0, 135, 300, Theme.Light, Theme.Ink);
            Chip(e.Role.ToString(), -80, 85, 160, Theme.RoleColor(e.Role), Color.white);
            Chip("Skill " + e.Skill + "/3", 90, 85, 140, Theme.Light, Theme.Ink);

            cardArea = UIFactory.Panel(transform, "CardArea", Theme.Light, true);
            UIFactory.Place(cardArea, 0, -140, 340, 390);

            var close = UIFactory.Button(transform, "X", 24, Theme.Accent, Color.white, () => screen.SelectWorker(-1));
            UIFactory.Place(close, 165, 345, 44, 44);

            cardContent = null;
            DrawCard();
        }

        public void Close()
        {
            index = -1;
            worker = null;
            gameObject.SetActive(false);
        }

        void Chip(string text, float x, float y, float w, Color bg, Color fg)
        {
            var chip = UIFactory.Panel(transform, "Chip", bg, true);
            UIFactory.Place(chip, x, y, w, 40);
            var label = UIFactory.Label(chip, text, 22, fg, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(label.rectTransform);
        }

        void DrawCard()
        {
            if (cardContent != null)
            {
                cardContent.gameObject.SetActive(false);
                Destroy(cardContent.gameObject);
            }
            shown = worker.Current;
            barFill = null;
            cardContent = UIFactory.Empty(cardArea, "Content");
            UIFactory.Stretch(cardContent);

            if (shown == null)
            {
                var empty = UIFactory.Label(cardContent, "KARTU KOSONG\n\nSeret kartu tugas\nke sini", 28, Theme.Ink);
                UIFactory.Stretch(empty.rectTransform);
                return;
            }

            var card = UIFactory.Panel(cardContent, "Card", Theme.Card, true);
            UIFactory.Place(card, 0, 40, TaskCardView.Width, TaskCardView.Height);
            card.localScale = Vector3.one * 0.82f;
            TaskCardView.DrawFace(card, shown.Template);

            barFill = UIFactory.Bar(cardContent, 0, -115, 300, 18, shown.Matched ? Theme.Good : Theme.Warn);

            var cancel = UIFactory.Button(cardContent, "BATALKAN", 22, Theme.Accent, Color.white,
                                          () => screen.CancelTask(index));
            UIFactory.Place(cancel, 0, -160, 220, 48);
        }

        public void Refresh()
        {
            if (worker == null) return;
            if (worker.Current != shown) DrawCard();
            if (barFill != null && shown != null) UIFactory.SetBar(barFill, shown.Progress01);
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (index < 0 || eventData.pointerDrag == null) return;
            var card = eventData.pointerDrag.GetComponent<TaskCardView>();
            if (card != null && card.Dragged != null) screen.TryAssign(index, card.Dragged);
        }
    }
}
