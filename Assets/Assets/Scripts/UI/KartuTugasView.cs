using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Prefab KartuTugas: kartu di bagian bawah yang bisa diseret ke karyawan
    public class KartuTugasView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                                  IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public Image pitaRole;
        public Text role;
        public Text judul;
        public Text info;
        public Text tersimpan;
        public CanvasGroup grup;
        [Tooltip("Seberapa tinggi kartu naik saat disorot mouse")]
        public float naikSaatDisorot = 155f;

        GameplayScreen screen;
        KartuTugasView bayangan; // kartu kecil yang mengikuti mouse
        float posisiAwalY;
        bool hover;

        public TaskCard Task { get; private set; }
        public TaskCard Dragged { get; private set; }

        public void Init(GameplayScreen owner, KartuTugasView ghost)
        {
            screen = owner;
            bayangan = ghost;
            posisiAwalY = ((RectTransform)transform).anchoredPosition.y;
        }

        public void Gambar(TaskCard task)
        {
            var t = task.Template;
            pitaRole.color = Theme.RoleColor(t.Role);
            role.text = t.Role.ToString().ToUpper();
            judul.text = t.Title;
            info.text = t.Hours + " jam kerja";
            tersimpan.text = task.Progress > 0f ? "Sudah " + (int)(task.Progress01 * 100f) + "%" : "";
        }

        public void Bind(TaskCard task)
        {
            Task = task;
            grup.alpha = task == null ? 0f : 1f;
            grup.blocksRaycasts = task != null;
            if (task == null) hover = false;
            else Gambar(task);
        }

        void Update()
        {
            if (screen == null) return;
            var rect = (RectTransform)transform;
            var pos = rect.anchoredPosition;
            float target = hover && Dragged == null ? posisiAwalY + naikSaatDisorot : posisiAwalY;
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
            if (screen == null || Task == null) return;
            Dragged = Task;
            bayangan.gameObject.SetActive(true);
            bayangan.Gambar(Task);
            grup.alpha = 0.35f;
            screen.SetDragging(Task);
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (Dragged == null) return;
            var ghost = (RectTransform)bayangan.transform;
            Vector2 local;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    (RectTransform)ghost.parent, eventData.position, eventData.pressEventCamera, out local))
                ghost.localPosition = local;
        }

        public void OnEndDrag(PointerEventData eventData) { CancelDrag(); }

        void OnDisable()
        {
            hover = false;
            if (Dragged == null) return;
            // Objek lain tidak boleh di-SetActive di sini; bayangan direset saat layar dibuka lagi
            Dragged = null;
            grup.alpha = Task == null ? 0f : 1f;
            screen.SetDragging(null);
        }

        public void CancelDrag()
        {
            if (Dragged == null) return;
            Dragged = null;
            if (bayangan != null) bayangan.gameObject.SetActive(false);
            grup.alpha = Task == null ? 0f : 1f;
            screen.SetDragging(null);
        }
    }
}
