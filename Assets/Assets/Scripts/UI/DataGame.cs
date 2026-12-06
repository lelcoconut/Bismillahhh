using System;
using MangaStudio.Core;
using UnityEngine;

namespace MangaStudio.UI
{
    // Isi game yang bisa diedit di Inspector.
    // Role (divisi) tidak diisi manual: otomatis ikut dari Speciality.
    [Serializable]
    public class DataKaryawan
    {
        public string nama;
        public Speciality speciality;
        public Sprite foto;
    }

    [Serializable]
    public class DataTugas
    {
        public string judul;
        public Speciality speciality;
        public float jamKerja = 5f;
    }
}
