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
        public Image latarRole;
        public Text role;
        public Button tombol;

        public void Tampilkan(Employee e, Sprite gambar)
        {
            foto.sprite = gambar;
            nama.text = e.Name;
            role.text = e.Role.ToString();
            latarRole.color = Theme.RoleColor(e.Role);
        }
    }
}
