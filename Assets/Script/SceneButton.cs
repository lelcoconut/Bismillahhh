using UnityEngine;
using UnityEngine.UI;

// Pasang di tombol mana pun untuk pindah scene dengan transisi iris.
// Tidak perlu mengisi OnClick: script ini menyambungkan sendiri ke komponen Button.
public class SceneButton : MonoBehaviour
{
    [Tooltip("Nama scene tujuan, harus sama persis dengan yang ada di Build Profiles.")]
    [SerializeField] private string sceneName = "MainMenu";

    [Tooltip("Lingkaran hitam menutup layar mulai dari posisi tombol ini.")]
    [SerializeField] private bool closeFromThisButton = true;

    [Tooltip("Matikan kalau kamu menyambungkan fungsi Go() sendiri lewat OnClick.")]
    [SerializeField] private bool autoHookButton = true;

    private void Awake()
    {
        if (!autoHookButton) return;
        Button btn = GetComponent<Button>();
        if (btn != null) btn.onClick.AddListener(Go);
    }

    public void Go()
    {
        IrisTransition.Go(sceneName, closeFromThisButton ? (RectTransform)transform : null);
    }
}
