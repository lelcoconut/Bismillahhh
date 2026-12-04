using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    public AudioSource bgmSource;
    public AudioSource sfxSource;

    // Musik
    public AudioClip musikMainMenu;
    public AudioClip musikGameplay;      // BARU

    // SFX (dipakai di semua scene)
    public AudioClip suaraHover;
    public AudioClip suaraKlik;
    public AudioClip suaraBack;

    public string namaSceneGameplay = "MainMenu";   // BARU: harus sama dengan nama scene menu
    public float durasiFadeMusik = 0.5f;            // BARU

    float volumeBGM;
    float volumeSFX;
    AudioClip klipTujuan;
    Coroutine fadeMusik;
    bool sedangFade = false;

    void Awake()
    {
        // Kalau AudioManager sudah ada (dari scene sebelumnya), hancurkan yang baru
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);   // tetap hidup saat pindah scene

        volumeBGM = PlayerPrefs.GetFloat("VolumeBGM", 0.5f);
        volumeSFX = PlayerPrefs.GetFloat("VolumeSFX", 0.5f);
        bgmSource.volume = volumeBGM;
        sfxSource.volume = volumeSFX;
        bgmSource.loop = true;

        SceneManager.sceneLoaded += SaatSceneDimuat;
    }

    void Start()
    {
        if (instance != this) return;
        PilihMusik(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= SaatSceneDimuat;
        }
    }

    void SaatSceneDimuat(Scene scene, LoadSceneMode mode)
    {
        PilihMusik(scene.name);
    }

    // Pilih musik sesuai scene. Scene menu = musik menu, scene lain = musik gameplay
    public void PilihMusik(string namaScene)
    {
        AudioClip baru;
        if (namaScene == namaSceneGameplay)
        {
            baru = musikGameplay;
        }
        else
        {
            baru = musikMainMenu;
           
        }

        if (baru == klipTujuan) return;   // musiknya sama, tidak perlu ganti
        klipTujuan = baru;

        if (fadeMusik != null)
        {
            StopCoroutine(fadeMusik);
        }
        fadeMusik = StartCoroutine(GantiMusik(baru));
    }

    IEnumerator GantiMusik(AudioClip baru)
    {
        sedangFade = true;

        // Musik lama dikecilkan sampai hilang
        if (bgmSource.isPlaying)
        {
            float awal = bgmSource.volume;
            float t = 0f;
            while (t != 1f)
            {
                t = Mathf.MoveTowards(t, 1f, Time.unscaledDeltaTime / durasiFadeMusik);
                bgmSource.volume = Mathf.Lerp(awal, 0f, t);
                yield return null;
            }
        }

        bgmSource.Stop();
        bgmSource.clip = baru;

        // Musik baru dimainkan dan dibesarkan pelan-pelan
        if (baru != null)
        {
            bgmSource.Play();
            float t2 = 0f;
            while (t2 != 1f)
            {
                t2 = Mathf.MoveTowards(t2, 1f, Time.unscaledDeltaTime / durasiFadeMusik);
                bgmSource.volume = Mathf.Lerp(0f, volumeBGM, t2);
                yield return null;
            }
        }

        bgmSource.volume = volumeBGM;
        sedangFade = false;
    }

    // ----- Volume (dipanggil oleh slider) -----
    public void AturVolumeBGM(float nilai)
    {
        volumeBGM = nilai;
        if (!sedangFade)
        {
            bgmSource.volume = nilai;
        }
        PlayerPrefs.SetFloat("VolumeBGM", nilai);
    }

    public void AturVolumeSFX(float nilai)
    {
        volumeSFX = nilai;
        sfxSource.volume = nilai;
        PlayerPrefs.SetFloat("VolumeSFX", nilai);
    }

    public float AmbilVolumeBGM() { return volumeBGM; }
    public float AmbilVolumeSFX() { return volumeSFX; }

    // ----- SFX -----
    public void MainkanHover() { sfxSource.PlayOneShot(suaraHover); }
    public void MainkanKlik() { sfxSource.PlayOneShot(suaraKlik); }
    public void MainkanBack() { sfxSource.PlayOneShot(suaraBack); }
}