using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Satu slot kartu tugas di bagian bawah. Bisa diseret ke meja karyawan.
    public class TaskCardView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                                IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public const float Width = 250f;
        public const float Height = 330f;
        const float RestY = -165f;
        const float HoverY = -10f;

        GameplayScreen screen;
        CanvasGroup group;
        RectTransform rect;
        RectTransform content;
        RectTransform ghost;
        bool hover;

        public TaskCard Task { get; private set; }
        public TaskCard Dragged { get; private set; }

        public static TaskCardView Create(GameplayScreen screen, Transform parent, float x)
        {
            var rt = UIFactory.Panel(parent, "TaskSlot", Theme.Card, true);
            UIFactory.Place(rt, x, RestY, Width, Height, 0.5f, 0f);
            rt.GetComponent<Image>().raycastTarget = true;

            var view = rt.gameObject.AddComponent<TaskCardView>();
            view.screen = screen;
            view.rect = rt;
            view.group = rt.gameObject.AddComponent<CanvasGroup>();
            return view;
        }

        public void Bind(TaskCard task)
        {
            if (Task == task && content != null) return;
            Task = task;
            if (content != null) Destroy(content.gameObject);
            content = null;

            group.alpha = task == null ? 0f : 1f;
            group.blocksRaycasts = task != null;
            if (task == null) { hover = false; return; }

            content = UIFactory.Empty(transform, "Content");
            UIFactory.Stretch(content);
            DrawFace(content, task.Template);
        }

        // Isi kartu tugas (dipakai juga oleh panel karyawan)
        public static void DrawFace(Transform parent, TaskTemplate t)
        {
            var band = UIFactory.Panel(parent, "Role", Theme.RoleColor(t.Role), true);
            UIFactory.Place(band, 0, 132, 226, 46);
            var role = UIFactory.Label(band, t.Role.ToString().ToUpper(), 26, Color.white, TextAnchor.MiddleCenter, true);
            UIFactory.Stretch(role.rectTransform);

            var title = UIFactory.Label(parent, t.Title, 30, Theme.TextLight, TextAnchor.MiddleCenter, true);
            UIFactory.Place(title, 0, 60, 220, 80);

            var info = UIFactory.Label(parent, t.Hours + " jam kerja\nBayaran " + t.Pay, 24, Theme.Light);
            UIFactory.Place(info, 0, -35, 220, 80);

            var hint = UIFactory.Label(parent, "Seret ke karyawan", 20, Theme.Light);
            UIFactory.Place(hint, 0, -125, 220, 30);
        }

        void Update()
        {
            float target = hover && Dragged == null ? HoverY : RestY;
            var pos = rect.anchoredPosition;
            pos.y = Mathf.Lerp(pos.y, target, 1f - Mathf.Exp(-18f * Time.unscaledDeltaTime));
            rect.anchoredPosition = pos;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (Task == null) return;
            hover = true;
            transform.SetAsLastSibling();
        }

        public void OnPointerExit(PointerEventData eventData) { hover = false; }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (Task == null) return;
            Dragged = Task;

            ghost = UIFactory.Panel(screen.transform, "Ghost", Theme.Card, true);
            UIFactory.Place(ghost, 0, 0, Width, Height);
            ghost.localScale = Vector3.one * 0.6f;
            DrawFace(ghost, Task.Template);
            var cg = ghost.gameObject.AddComponent<CanvasGroup>();
            cg.alpha = 0.9f;
            cg.blocksRaycasts = false; // supaya meja di bawahnya tetap menerima drop

            group.alpha = 0.35f;
            screen.SetDragging(Task);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (ghost == null) return;
            Vector2 local;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)screen.transform, eventData.position, eventData.pressEventCamera, out local))
                ghost.anchoredPosition = local;
        }

        public void OnEndDrag(PointerEventData eventData) { StopDrag(); }

        void OnDisable() { StopDrag(); }

        void StopDrag()
        {
            if (ghost != null) Destroy(ghost.gameObject);
            ghost = null;
            if (Dragged == null) return;
            Dragged = null;
            group.alpha = Task == null ? 0f : 1f;
            screen.SetDragging(null);
        }
    }
}
