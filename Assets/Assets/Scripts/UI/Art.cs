using System;
using System.Collections.Generic;
using MangaStudio.Core;
using UnityEngine;

namespace MangaStudio.UI
{
    // Gambar sementara dibuat lewat kode, jadi game langsung jalan tanpa aset.
    // Mau pakai art sendiri? Taruh PNG di Assets/Resources/Art/ dengan nama:
    // desk, chair, employee_0 ... employee_15  (Texture Type: Sprite, mode Single)
    public static class Art
    {
        static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

        public static Sprite Rounded { get { return Get("rounded", () => MakeRounded(false)); } }
        public static Sprite Outline { get { return Get("outline", () => MakeRounded(true)); } }
        public static Sprite Desk { get { return Get("desk", MakeDesk); } }
        public static Sprite Chair { get { return Get("chair", MakeChair); } }

        public static Sprite Face(Employee e)
        {
            return Get("employee_" + e.Id, () => MakeFace(e));
        }

        static Sprite Get(string key, Func<Sprite> make)
        {
            Sprite s;
            if (cache.TryGetValue(key, out s) && s != null) return s;
            s = Resources.Load<Sprite>("Art/" + key);
            if (s == null) s = make();
            cache[key] = s;
            return s;
        }

        static Texture2D NewTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(new Color32[w * h]); // transparan
            return tex;
        }

        static void Fill(Texture2D tex, int x, int y, int w, int h, Color c)
        {
            for (int i = x; i < x + w; i++)
                for (int j = y; j < y + h; j++)
                    tex.SetPixel(i, j, c);
        }

        static Sprite ToSprite(Texture2D tex)
        {
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
        }

        static Sprite MakeRounded(bool outlineOnly)
        {
            const int size = 32;
            const float radius = 10f;
            const float thickness = 3f;
            var tex = NewTexture(size, size);
            tex.filterMode = FilterMode.Bilinear;
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
                {
                    float px = x + 0.5f, py = y + 0.5f;
                    float dx = px - Mathf.Clamp(px, radius, size - radius);
                    float dy = py - Mathf.Clamp(py, radius, size - radius);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    bool inside = d <= radius;
                    if (outlineOnly)
                    {
                        bool inner = px > thickness && px < size - thickness &&
                                     py > thickness && py < size - thickness && d <= radius - thickness;
                        inside = inside && !inner;
                    }
                    if (inside) tex.SetPixel(x, y, Color.white);
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
                                 SpriteMeshType.FullRect, new Vector4(12, 12, 12, 12));
        }

        static Sprite MakeDesk()
        {
            var t = NewTexture(48, 32);
            var wood = Theme.Hex(0x9C6B45);
            var dark = Theme.Hex(0x4A2E1E);
            var mid = Theme.Hex(0x7A5034);
            Fill(t, 0, 16, 48, 16, dark);
            Fill(t, 1, 17, 46, 14, wood);
            Fill(t, 4, 26, 40, 1, mid);
            Fill(t, 8, 21, 30, 1, mid);
            Fill(t, 2, 0, 5, 16, dark);
            Fill(t, 3, 1, 3, 15, mid);
            Fill(t, 30, 0, 16, 16, dark);
            Fill(t, 31, 1, 14, 14, mid);
            Fill(t, 35, 10, 6, 1, Theme.Light);
            Fill(t, 35, 5, 6, 1, Theme.Light);
            // kertas manga di atas meja
            Fill(t, 14, 19, 10, 9, Color.white);
            Fill(t, 15, 24, 8, 1, dark);
            Fill(t, 15, 21, 4, 2, dark);
            Fill(t, 20, 21, 3, 2, dark);
            return ToSprite(t);
        }

        static Sprite MakeChair()
        {
            var t = NewTexture(24, 32);
            var frame = Theme.Hex(0x1F232B);
            var seat = Theme.Hex(0x56626F);
            Fill(t, 4, 14, 16, 17, frame);
            Fill(t, 6, 16, 12, 13, seat);
            Fill(t, 3, 10, 18, 4, frame);
            Fill(t, 11, 3, 2, 7, frame);
            Fill(t, 5, 2, 14, 2, frame);
            Fill(t, 4, 0, 3, 2, frame);
            Fill(t, 17, 0, 3, 2, frame);
            return ToSprite(t);
        }

        static Sprite MakeFace(Employee e)
        {
            var t = NewTexture(24, 24);
            int[] hairColors = { 0x5A3320, 0x1E1B22, 0xA8642C, 0x38271F };
            var hair = Theme.Hex(hairColors[e.Id % hairColors.Length]);
            var skin = Theme.Hex(e.Id % 3 == 0 ? 0xF2C49B : 0xE3AD84);
            var shirt = Theme.RoleColor(e.Role);
            var eye = Theme.Ink;

            Fill(t, 3, 0, 18, 7, shirt);
            Fill(t, 10, 4, 4, 3, Color.white);
            Fill(t, 6, 7, 12, 12, skin);
            Fill(t, 5, 17, 14, 5, hair);
            Fill(t, 7, 22, 10, 1, hair);
            Fill(t, 5, 12, 2, 6, hair);
            Fill(t, 17, 12, 2, 6, hair);
            if (e.Id % 2 == 0) // variasi rambut panjang
            {
                Fill(t, 4, 6, 2, 12, hair);
                Fill(t, 18, 6, 2, 12, hair);
            }
            else
            {
                Fill(t, 8, 15, 6, 2, hair); // poni
            }
            Fill(t, 9, 12, 2, 2, eye);
            Fill(t, 14, 12, 2, 2, eye);
            Fill(t, 11, 9, 3, 1, Theme.Hex(0x9B4A3A));
            return ToSprite(t);
        }
    }
}
