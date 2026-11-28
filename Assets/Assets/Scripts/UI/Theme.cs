using MangaStudio.Core;
using UnityEngine;

namespace MangaStudio.UI
{
    // Warna diambil dari mockup. Ganti di sini kalau mau tema lain.
    public static class Theme
    {
        public static readonly Color Background = Hex(0x736161);
        public static readonly Color Dark       = Hex(0x3C2A2A);
        public static readonly Color Card       = Hex(0x4F1B1B);
        public static readonly Color CardAlt    = Hex(0x5A2D2D);
        public static readonly Color Accent     = Hex(0xA32B2B);
        public static readonly Color Light      = Hex(0xD9D9D9);
        public static readonly Color Paper      = Hex(0xFFFFFF);
        public static readonly Color Ink        = Hex(0x1B1818);
        public static readonly Color TextLight  = Hex(0xF4EDED);
        public static readonly Color Good       = Hex(0x4CAF50);
        public static readonly Color Warn       = Hex(0xF2B632);
        public static readonly Color Bad        = Hex(0xD9534F);
        public static readonly Color Select     = Hex(0x2196F3);

        public static Color RoleColor(Role role)
        {
            switch (role)
            {
                case Role.Penulis: return Hex(0x3D7BD9);
                case Role.Sketser: return Hex(0xD97B29);
                case Role.Inker:   return Hex(0x8757C9);
                default:           return Hex(0x2E9E73);
            }
        }

        public static Color Hex(int rgb)
        {
            return new Color32((byte)(rgb >> 16), (byte)((rgb >> 8) & 255), (byte)(rgb & 255), 255);
        }
    }
}
