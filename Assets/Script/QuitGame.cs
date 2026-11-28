using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public void KeluarGame()
    {
        Debug.Log("Tombol Exit ditekan - Keluar dari game.");
        Application.Quit();

        // Tambahan agar tetap menghentikan Play Mode saat dites di Unity Editor
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}