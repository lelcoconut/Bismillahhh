using System.IO;
using MangaStudio.Core;
using MangaStudio.UI;
using UnityEditor;
using UnityEngine;

namespace MangaStudio.EditorTools
{
    // Membuat PNG sementara di Assets/Art/Placeholder.
    // File yang sudah ada TIDAK ditimpa, jadi gambar pengganti dari artist aman.
    public static class PlaceholderArt
    {
        public const string Folder = "Assets/Art/Placeholder";

        public static Sprite Kotak(string name) { return Save(name, () => Rounded(false), false, 12); }
        public static Sprite Garis() { return Save("garis_meja", () => Rounded(true), false, 12); }
        public static Sprite Bulat() { return Save("bulat", Circle, false, 0); }
        public static Sprite KepalaPanah() { return Save("panah_kepala", Triangle, false, 0); }
        public static Sprite LatarStudio() { return Save("latar_studio", Stage, true, 0); }
        public static Sprite Meja() { return Save("meja", Desk, true, 0); }
        public static Sprite Kursi() { return Save("kursi", Chair, true, 0); }

        public static Sprite Latar()
        {
            return Save("latar", () =>
            {
                var t = NewTexture(16, 9);
                Fill(t, 0, 0, 16, 9, Theme.Background);
                return t;
            }, true, 0);
        }

        public static Sprite Foto(int id, string name, Role role)
        {
            return Save("foto_" + name, () => Face(id, role), true, 0);
        }

        static Sprite Save(string name, System.Func<Texture2D> draw, bool pixelArt, int border)
        {
            Directory.CreateDirectory(Folder);
            string path = Folder + "/" + name + ".png";
            if (!File.Exists(path))
            {
                var texture = draw();
                texture.Apply();
                File.WriteAllBytes(path, texture.EncodeToPNG());
                Object.DestroyImmediate(texture);
                AssetDatabase.Refresh();

                var importer = (TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.spriteBorder = new Vector4(border, border, border, border);
                importer.filterMode = pixelArt ? FilterMode.Point : FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        static Texture2D NewTexture(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels32(new Color32[w * h]); // transparan
            return tex;
        }

        static void Fill(Texture2D tex, int x, int y, int w, int h, Color c)
        {
            for (int i = x; i < x + w; i++)
                for (int j = y; j < y + h; j++)
                    tex.SetPixel(i, j, c);
        }

        static Texture2D Circle()
        {
            const int size = 48;
            var tex = NewTexture(size, size);
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - 24f) * (x + 0.5f - 24f) + (y + 0.5f - 24f) * (y + 0.5f - 24f));
                    float a = Mathf.Clamp01(23.5f - d + 0.5f);
                    if (a > 0f) tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            return tex;
        }

        // Segitiga menunjuk ke atas, untuk ujung panah bidik
        static Texture2D Triangle()
        {
            const int size = 48;
            var tex = NewTexture(size, size);
            for (int y = 0; y < size; y++)
            {
                float half = 22f * (1f - y / 47f);
                for (int x = 0; x < size; x++)
                    if (Mathf.Abs(x + 0.5f - 24f) <= half + 0.5f) tex.SetPixel(x, y, Color.white);
            }
            return tex;
        }

        // Ruang kerja: dinding di atas, lantai kayu di bawah
        static Texture2D Stage()
        {
            const int w = 96, h = 54, horizon = 26;
            var t = NewTexture(w, h);
            var floorA = Theme.Hex(0x5A4339);
            var floorB = Theme.Hex(0x4E382F);
            var line = Theme.Hex(0x2B1F1F);
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Color c;
                    if (y < horizon)
                    {
                        bool seam = x % 24 == (y / 6 % 2 == 0 ? 0 : 12);
                        c = (y / 6 % 2 == 0) ? floorA : floorB;
                        if (seam || y % 6 == 0) c = Color.Lerp(c, line, 0.45f);
                    }
                    else if (y == horizon) c = line;
                    else
                    {
                        float k = (y - horizon) / (float)(h - horizon);
                        c = Color.Lerp(Theme.Hex(0x7A6868), Theme.Hex(0x4B3D3F), k);
                        if (x % 16 == 0) c = Color.Lerp(c, line, 0.25f);
                    }
                    t.SetPixel(x, y, c);
                }
            }
            return t;
        }

        static Texture2D Rounded(bool outlineOnly)
        {
            const int size = 32;
            const float radius = 10f;
            const float thickness = 3f;
            var tex = NewTexture(size, size);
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
            return tex;
        }

        static Texture2D Desk()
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
            Fill(t, 14, 19, 10, 9, Color.white);
            Fill(t, 15, 24, 8, 1, dark);
            Fill(t, 15, 21, 4, 2, dark);
            Fill(t, 20, 21, 3, 2, dark);
            return t;
        }

        static Texture2D Chair()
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
            return t;
        }

        static Texture2D Face(int id, Role role)
        {
            var t = NewTexture(24, 24);
            int[] hairColors = { 0x5A3320, 0x1E1B22, 0xA8642C, 0x38271F };
            var hair = Theme.Hex(hairColors[id % hairColors.Length]);
            var skin = Theme.Hex(id % 3 == 0 ? 0xF2C49B : 0xE3AD84);

            Fill(t, 3, 0, 18, 7, Theme.RoleColor(role));
            Fill(t, 10, 4, 4, 3, Color.white);
            Fill(t, 6, 7, 12, 12, skin);
            Fill(t, 5, 17, 14, 5, hair);
            Fill(t, 7, 22, 10, 1, hair);
            Fill(t, 5, 12, 2, 6, hair);
            Fill(t, 17, 12, 2, 6, hair);
            if (id % 2 == 0)
            {
                Fill(t, 4, 6, 2, 12, hair);
                Fill(t, 18, 6, 2, 12, hair);
            }
            else Fill(t, 8, 15, 6, 2, hair);
            Fill(t, 9, 12, 2, 2, Theme.Ink);
            Fill(t, 14, 12, 2, 2, Theme.Ink);
            Fill(t, 11, 9, 3, 1, Theme.Hex(0x9B4A3A));
            return t;
        }
    }
}
