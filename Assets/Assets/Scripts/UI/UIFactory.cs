using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Fungsi bantu untuk membuat elemen uGUI lewat kode.
    public static class UIFactory
    {
        static Font font;

        public static Font Font
        {
            get
            {
                if (font == null)
                {
#if UNITY_2022_2_OR_NEWER
                    font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
                    font = Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
                }
                return font;
            }
        }

        public static RectTransform Empty(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        // Kotak berwarna. Secara default tidak menangkap klik.
        public static RectTransform Panel(Transform parent, string name, Color color, bool rounded = false)
        {
            var rt = Empty(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;
            if (rounded)
            {
                img.sprite = Art.Rounded;
                img.type = Image.Type.Sliced;
            }
            return rt;
        }

        public static Image Picture(Transform parent, string name, Sprite sprite)
        {
            var rt = Empty(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;
            return img;
        }

        public static Text Label(Transform parent, string text, int size, Color color,
                                 TextAnchor align = TextAnchor.MiddleCenter, bool bold = false)
        {
            var rt = Empty(parent, "Label");
            var t = rt.gameObject.AddComponent<Text>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static Button Button(Transform parent, string text, int fontSize, Color background,
                                    Color textColor, UnityAction onClick)
        {
            var rt = Panel(parent, "Button " + text, background, true);
            var img = rt.GetComponent<Image>();
            img.raycastTarget = true;
            var button = rt.gameObject.AddComponent<Button>();
            button.targetGraphic = img;
            if (onClick != null) button.onClick.AddListener(onClick);
            var label = Label(rt, text, fontSize, textColor, TextAnchor.MiddleCenter, true);
            Stretch(label.rectTransform);
            return button;
        }

        // Posisi relatif terhadap titik jangkar (anchor) di parent. (0.5,0.5) = tengah.
        public static RectTransform Place(Component c, float x, float y, float w, float h,
                                          float anchorX = 0.5f, float anchorY = 0.5f)
        {
            var rt = (RectTransform)c.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(anchorX, anchorY);
            rt.anchoredPosition = new Vector2(x, y);
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        public static void Stretch(RectTransform rt, float padding = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padding, padding);
            rt.offsetMax = new Vector2(-padding, -padding);
        }

        // Progress bar: isi diatur dengan SetBar(fill, 0..1)
        public static RectTransform Bar(Transform parent, float x, float y, float w, float h, Color fillColor)
        {
            var back = Panel(parent, "Bar", Theme.Ink);
            Place(back, x, y, w, h);
            var fill = Panel(back, "Fill", fillColor);
            SetBar(fill, 0f);
            return fill;
        }

        public static void SetBar(RectTransform fill, float value)
        {
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = new Vector2(Mathf.Clamp01(value), 1f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;
        }

        // Deretan kotak kecil untuk skill / energi / bintang
        public static void Pips(Transform parent, float x, float y, int filled, int total, float size, Color on)
        {
            float gap = size * 0.35f;
            float start = x - ((total - 1) * (size + gap)) / 2f;
            for (int i = 0; i < total; i++)
            {
                var pip = Panel(parent, "Pip", i < filled ? on : new Color(0, 0, 0, 0.35f), true);
                Place(pip, start + i * (size + gap), y, size, size);
            }
        }
    }
}
