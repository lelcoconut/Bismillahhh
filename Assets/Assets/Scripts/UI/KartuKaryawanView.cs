using MangaStudio.Core;
using UnityEngine;
using UnityEngine.UI;

namespace MangaStudio.UI
{
    // Prefab KartuKaryawan
    public class KartuKaryawanView : MonoBehaviour
    {
        public Image bingkai;   // warna biru saat dipilih
        public Image foto;
        public Text nama;
        public Image latarRole; // pita berwarna sesuai Role (divisi)
        public Text role;       // isi pita: nama Speciality
        public Text divisi;     // nama Role (divisi), di bawah pita

        public Button tombol;

        public void Tampilkan(Employee e, Sprite gambar)
        {
            foto.sprite = gambar;
            nama.text = e.Name;
            role.text = RoleInfo.Name(e.Speciality);
            latarRole.color = Theme.RoleColor(e.Role);
            if (divisi != null)
            {
                divisi.text = RoleInfo.Name(e.Role);
                divisi.color = Theme.RoleColor(e.Role);
            }
        }
    }
}
