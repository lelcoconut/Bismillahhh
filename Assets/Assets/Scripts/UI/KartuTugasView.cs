using MangaStudio.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Prefab KartuTugas: kartu di tangan, tersusun melengkung seperti Slay the Spire.
    // Disorot mouse = naik dan membesar. Diseret = muncul panah bidik ke karyawan.
    public class KartuTugasView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
                                  IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [Header("Isi kartu")]
        public Image bingkai;
        public Image seni;
        public Text hurufSeni;
        public Image pitaRole;
        public Text role;
        public Text judul;
        public Text info;
        public Text tersimpan;
        public Text jam;
        public CanvasGroup grup;

        [Header("Gerak kartu di tangan")]
        public float jarakKartu = 215f;
        public float tinggiTangan = -395f;
        public float lengkung = 14f;
        public float miring = 3f;
        public float skalaSorot = 1.3f;
        public float tinggiSorot = -330f;
        public float kecepatan = 14f;

        GameplayScreen screen;
        int slot, jumlah;
        bool hover, seret;
        float sudut;

        public TaskCard Task { get; private set; }
        public TaskCard Dragged { get; private set; }

        // Dipakai layar untuk mengatur tumpukan gambar (yang disorot paling depan)
        public int UrutanGambar
        {
            get
            {
                if (hover || seret) return 100;
                return Task == null ? -1 : slot;
            }
        }

        public void Init(GameplayScreen owner) { screen = owner; }

        public void Atur(int index, int count)
        {
            slot = index;
            jumlah = count;
        }

        public void Gambar(TaskCard task)
        {
            var t = task.Template;
            var warna = Theme.RoleColor(t.Role);
            bingkai.color = warna;
            pitaRole.color = warna;
            warna.a = 0.55f;
            seni.color = warna;
            hurufSeni.text = RoleInfo.Code(t.Speciality);
            role.text = RoleInfo.Name(t.Speciality); // pita: nama Speciality, warnanya mengikuti Role
            judul.text = t.Title;
            jam.text = t.Hours.ToString();
            info.text = RoleInfo.Name(t.Role) + "\n" + t.Hours + " jam kerja\nSpeciality lain: lambat";
            tersimpan.text = task.Progress > 0f ? "Sudah " + (int)(task.Progress01 * 100f) + "%" : "";
        }

        // dariTumpukan = posisi tumpukan tugas, tempat kartu baru muncul
        public void Bind(TaskCard task, Vector2 dariTumpukan)
        {
            bool baru = task != null && task != Task;
            Task = task;
            grup.alpha = task == null ? 0f : 1f;
            grup.blocksRaycasts = task != null;
            if (task == null)
            {
                hover = false;
                return;
            }
            Gambar(task);
            if (baru)
            {
                var rect = (RectTransform)transform;
                rect.anchoredPosition = dariTumpukan;
                rect.localScale = new Vector3(0.3f, 0.3f, 1f);
                rect.localEulerAngles = new Vector3(0f, 0f, 0f);
                sudut = 0f;
            }
        }

        void Update()
        {
            if (screen == null || Task == null) return;

            float t = slot - (jumlah - 1) * 0.5f;
            float x = t * jarakKartu;
            float y = tinggiTangan - t * t * lengkung;
            float s = 1f;
            float a = -t * miring;

            if (seret)
            {
                var asal = screen.AsalPanah;
                x = asal.x;
                y = asal.y - 150f;
                s = 0.9f;
                a = 0f;
            }
            else if (hover && !screen.SedangSeret)
            {
                y = tinggiSorot;
                s = skalaSorot;
                a = 0f;
            }

            float k = 1f - Mathf.Exp(-kecepatan * Time.unscaledDeltaTime);
            var rect = (RectTransform)transform;
            var pos = rect.anchoredPosition;
            pos.x = Mathf.Lerp(pos.x, x, k);
            pos.y = Mathf.Lerp(pos.y, y, k);
            rect.anchoredPosition = pos;
            float skala = Mathf.Lerp(rect.localScale.x, s, k);
            rect.localScale = new Vector3(skala, skala, 1f);
            sudut = Mathf.Lerp(sudut, a, k);
            rect.localEulerAngles = new Vector3(0f, 0f, sudut);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (Task == null || screen == null || screen.SedangSeret) return;
            hover = true;
            screen.SusunUrutan();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hover = false;
            if (screen != null) screen.SusunUrutan();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (screen == null || Task == null) return;
            Dragged = Task;
            seret = true;
            hover = false;
            screen.SetDragging(Task);
            screen.SusunUrutan();
            OnDrag(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (Dragged == null) return;
            Vector2 local;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    screen.AkarPanah, eventData.position, eventData.pressEventCamera, out local))
                screen.UpdatePanah(local);
        }

        public void OnEndDrag(PointerEventData eventData) { CancelDrag(); }

        void OnDisable()
        {
            // Objek lain tidak disentuh di sini; layar menyembunyikan panah sendiri
            hover = false;
            seret = false;
            if (Dragged == null) return;
            Dragged = null;
            screen.SetDragging(null);
        }

        public void CancelDrag()
        {
            hover = false;
            seret = false;
            if (Dragged == null) return;
            Dragged = null;
            screen.SetDragging(null);
            screen.SusunUrutan();
        }
    }
}
