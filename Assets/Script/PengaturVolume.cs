using UnityEngine;
using UnityEngine.UI;

public class PengaturVolume : MonoBehaviour
{
    public Slider bgmSlider;
    public Slider sfxSlider;

    void Start()
    {
        if (AudioManager.instance == null) return;

        // Atur posisi slider sesuai volume tersimpan
        bgmSlider.value = AudioManager.instance.AmbilVolumeBGM();
        sfxSlider.value = AudioManager.instance.AmbilVolumeSFX();

        // Slider digeser = volume berubah
        bgmSlider.onValueChanged.AddListener(AudioManager.instance.AturVolumeBGM);
        sfxSlider.onValueChanged.AddListener(AudioManager.instance.AturVolumeSFX);
    }
}