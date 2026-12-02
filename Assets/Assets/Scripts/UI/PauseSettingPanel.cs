using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Menghubungkan slider BGM dan SFX di pause menu dengan pengaturan volume game.
/// Memakai kunci PlayerPrefs yang sama dengan AudioManager ("VolumeBGM" dan "VolumeSFX"),
/// sehingga pengaturan dari pause menu dan Main Menu saling terbawa.
///
/// Pasang di objek yang SELALU AKTIF (misalnya Pause Controller), bukan di dalam kertas,
/// supaya volume awal sudah diterapkan sejak scene dimulai.
/// </summary>
public class PauseSettingsPanel : MonoBehaviour
{
    [Header("Slider di kertas Setting")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("AudioSource di scene ini yang ikut diatur (boleh kosong)")]
    [Tooltip("Musik latar yang volumenya mengikuti slider BGM")]
    [SerializeField] private AudioSource[] bgmSources;
    [Tooltip("Efek suara (termasuk suara kertas) yang volumenya mengikuti slider SFX")]
    [SerializeField] private AudioSource[] sfxSources;

    private const string KeyBGM = "VolumeBGM";
    private const string KeySFX = "VolumeSFX";
    private const float DefaultVolume = 0.5f;

    private void Awake()
    {
        float bgm = Mathf.Clamp01(PlayerPrefs.GetFloat(KeyBGM, DefaultVolume));
        float sfx = Mathf.Clamp01(PlayerPrefs.GetFloat(KeySFX, DefaultVolume));

        // Isi posisi slider tanpa memicu event, lalu terapkan volumenya sendiri
        bgmSlider.SetValueWithoutNotify(bgm);
        sfxSlider.SetValueWithoutNotify(sfx);

        ApplyBGM(bgm);
        ApplySFX(sfx);

        bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXChanged);
    }

    private void OnDestroy()
    {
        if (bgmSlider != null) bgmSlider.onValueChanged.RemoveListener(OnBGMChanged);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSFXChanged);
    }

    private void OnBGMChanged(float value)
    {
        PlayerPrefs.SetFloat(KeyBGM, value);
        ApplyBGM(value);
    }

    private void OnSFXChanged(float value)
    {
        PlayerPrefs.SetFloat(KeySFX, value);
        ApplySFX(value);
    }

    private void ApplyBGM(float value)
    {
        foreach (AudioSource source in bgmSources)
        {
            if (source != null) source.volume = value;
        }

        // Kalau AudioManager kebetulan ada di scene ini, ikut atur juga
        if (AudioManager.instance != null && AudioManager.instance.bgmSource != null)
            AudioManager.instance.bgmSource.volume = value;
    }

    private void ApplySFX(float value)
    {
        foreach (AudioSource source in sfxSources)
        {
            if (source != null) source.volume = value;
        }

        if (AudioManager.instance != null && AudioManager.instance.sfxSource != null)
            AudioManager.instance.sfxSource.volume = value;
    }
}