using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource bgmSource;
    public AudioSource sfxSource;

    public AudioClip musikMainMenu;
    public AudioClip suaraHover;
    public AudioClip suaraKlik;
    public AudioClip suaraBack;

    public Slider bgmSlider;
    public Slider sfxSlider;

    void Awake()
    {
        instance = this;   // wajib ada, supaya script lain bisa memanggil AudioManager
    }

    void Start()
    {
        float volumeBGM = PlayerPrefs.GetFloat("VolumeBGM", 0.5f);
        float volumeSFX = PlayerPrefs.GetFloat("VolumeSFX", 0.5f);

        bgmSlider.value = volumeBGM;
        sfxSlider.value = volumeSFX;
        bgmSource.volume = volumeBGM;
        sfxSource.volume = volumeSFX;

        bgmSlider.onValueChanged.AddListener(AturVolumeBGM);
        sfxSlider.onValueChanged.AddListener(AturVolumeSFX);

        bgmSource.clip = musikMainMenu;
        bgmSource.loop = true;
        bgmSource.Play();
        Debug.Log("BGM diputar: " + musikMainMenu);
    }

    void AturVolumeBGM(float nilai)
    {
        bgmSource.volume = nilai;
        PlayerPrefs.SetFloat("VolumeBGM", nilai);
    }

    void AturVolumeSFX(float nilai)
    {
        sfxSource.volume = nilai;
        PlayerPrefs.SetFloat("VolumeSFX", nilai);
    }

    public void MainkanHover() { sfxSource.PlayOneShot(suaraHover); }
    public void MainkanKlik() { sfxSource.PlayOneShot(suaraKlik); }
    public void MainkanBack() { sfxSource.PlayOneShot(suaraBack); }
}