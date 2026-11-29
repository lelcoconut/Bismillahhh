using System;
using MangaStudio.Core;
using UnityEngine;

namespace MangaStudio.UI
{
    // Isi game yang bisa diedit di Inspector
    [Serializable]
    public class DataKaryawan
    {
        public string nama;
        public Role role;
        public Sprite foto;
    }

    [Serializable]
    public class DataTugas
    {
        public string judul;
        public Role role;
        public float jamKerja = 5f;
    }
}
