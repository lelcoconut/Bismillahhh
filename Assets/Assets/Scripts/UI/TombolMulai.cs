using UnityEngine;
using UnityEngine.SceneManagement;

namespace MangaStudio.UI
{
    // Untuk tombol "Mulai" di main menu buatan tim:
    // tempel script ini ke sebuah objek, lalu di Button > On Click pilih TombolMulai.Mulai
    public class TombolMulai : MonoBehaviour
    {
        public string namaSceneGameplay = "Gameplay";

        public void Mulai()
        {
            SceneManager.LoadScene(namaSceneGameplay);
        }
    }
}
